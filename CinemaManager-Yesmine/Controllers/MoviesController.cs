using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaManager_Yesmine.Models.Cinema;

namespace CinemaManager_Yesmine.Controllers
{
    public class MoviesController : Controller
    {
        private readonly CinemaDbContext _context;

        //MOVIESANDTHEIRPRODS
        public MoviesController(CinemaDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> MoviesAndTheirProds()
        {
            var movies = _context.Movies
                                 .Include(m => m.Producer);

            return View(await movies.ToListAsync());
        }

        //MoviesAndTheirProds_UsingModel
        public IActionResult MoviesAndTheirProds_UsingModel()
        {
            var result =
                from m in _context.Movies
                join p in _context.Producers
                on m.ProducerId equals p.Id
                select new CinemaManager_Yesmine.Models.Cinema.ProdMovie
                {
                    mTitle = m.Title,
                    mGenre = m.Genre,
                    pName = p.Name,
                    pNat = p.Nationality
                };

            return View(result.ToList());
        }

        //MyMovies
        public IActionResult MyMovies(int id)
        {
            var result =
                from m in _context.Movies
                join p in _context.Producers
                on m.ProducerId equals p.Id
                where p.Id == id
                select new CinemaManager_Yesmine.Models.Cinema.ProdMovie
                {
                    mTitle = m.Title,
                    mGenre = m.Genre,
                    pName = p.Name,
                    pNat = p.Nationality
                };

            return View(result.ToList());
        }

        //search by title
        public IActionResult SearchByTitle(string critere)
        {
            var movies = from m in _context.Movies select m;

            if (!string.IsNullOrEmpty(critere))
            {
                movies = movies.Where(m => m.Title.Contains(critere));
            }

            return View(movies.ToList());
        }

        //search by genre
        public IActionResult SearchByGenre(string critere)
        {
            var movies = from m in _context.Movies select m;

            if (!string.IsNullOrEmpty(critere))
            {
                movies = movies.Where(m => m.Genre.Contains(critere));
            }

            return View(movies.ToList());
        }

        public IActionResult SearchBy2(string genre, string title)
        {
            var movies = _context.Movies.AsQueryable();

            // filtre par titre
            if (!string.IsNullOrEmpty(title))
            {
                movies = movies.Where(m => m.Title.Contains(title));
            }

            // filtre par genre
            if (!string.IsNullOrEmpty(genre) && genre != "All")
            {
                movies = movies.Where(m => m.Genre == genre);
            }

            // récupérer tous les genres
            ViewBag.Genres = _context.Movies
                                     .Select(m => m.Genre)
                                     .Distinct()
                                     .ToList();

            return View(movies.ToList());
        }



        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var cinemaDbContext = _context.Movies.Include(m => m.Producer);
            return View(await cinemaDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Genre,ProducerId")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", movie.ProducerId);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", movie.ProducerId);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ProducerId")] Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Id", movie.ProducerId);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.Producer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }

    }
}
