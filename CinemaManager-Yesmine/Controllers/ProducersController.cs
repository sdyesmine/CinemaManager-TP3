using CinemaManager_Yesmine.Models.Cinema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager_Yesmine.Controllers
{
    public class ProducersController : Controller
    {
        CinemaDbContext _context;

        public ProducersController(CinemaDbContext context)
        {
            _context = context;
        }

        //ProdsAndTheirMovies
        public async Task<IActionResult> ProdsAndTheirMovies()
        {
            var producers = _context.Producers
                                    .Include(p => p.Movies);

            return View(await producers.ToListAsync());
        }



        //rodsAndTheirMovies_UsingModel
        public IActionResult ProdsAndTheirMovies_UsingModel()
        {
            var result =
                from p in _context.Producers
                join m in _context.Movies
                on p.Id equals m.ProducerId
                select new CinemaManager_Yesmine.Models.Cinema.ProdMovie
                {
                    mTitle = m.Title,
                    mGenre = m.Genre,
                    pName = p.Name,
                    pNat = p.Nationality
                };

            return View(result.ToList());
        }

        // GET: ProducersController
        public IActionResult Index()
        {
            var producers = _context.Producers.ToList();
            return View(producers);
        }


        // GET: ProducersController/Details/5
        public IActionResult Details(int id)
        {
            var producer = _context.Producers.Find(id);

            if (producer == null)
                return NotFound();

            return View(producer);
        }


        // GET: ProducersController/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: ProducersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producer producer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(producer);
        }


        // GET: ProducersController/Edit/5
        public IActionResult Edit(int id)
        {
            var producer = _context.Producers.Find(id);

            if (producer == null)
                return NotFound();

            return View(producer);
        }


        // POST: ProducersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Producer producer)
        {
            if (id != producer.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(producer);
        }


        // GET: ProducersController/Delete/5
        public IActionResult Delete(int id)
        {
            var producer = _context.Producers.Find(id);

            if (producer == null)
                return NotFound();

            return View(producer);
        }


        // POST: ProducersController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producer = _context.Producers.Find(id);

            if (producer != null)
            {
                _context.Remove(producer);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }




    }
}
