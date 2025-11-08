using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Peliculas.Core.Dtos;
using Peliculas.Core.Interfaces;
using System.Threading.Tasks;

namespace Peliculas.Presentacion.Mvc.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly IPeliculaReglasDeNegocio reglasDeNegocio;

        public PeliculasController(IPeliculaReglasDeNegocio reglasDeNegocio)
        {
            this.reglasDeNegocio = reglasDeNegocio;
        }

        // GET: PeliculasController
        public async Task<ActionResult> Index(PaginadorDtoIn paginador)
        {
            var paginadorDto = await reglasDeNegocio.ObtenerAsync(paginador);

            return View(paginadorDto);
        }

        // GET: PeliculasController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var pelicula = await reglasDeNegocio.ObtenerAsync(id.ToString());

            return View(pelicula);
        }

        // GET: PeliculasController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PeliculasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(PeliculaDtoIn pelicula)
        {
            try
            {
                await reglasDeNegocio.AgregarAsync(pelicula);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PeliculasController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var pelicula = await reglasDeNegocio.ObtenerAsync(id.ToString());
            ViewBag.peliculaId = id;

            return View(new PeliculaDtoUpd
            {
                Sinopsis = pelicula.Sinopsis,
                Titulo = pelicula.Titulo,
                Trailer = pelicula.Trailer
            });
        }

        // POST: PeliculasController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, PeliculaDtoUpd pelicula)
        {
            try
            {
                await reglasDeNegocio.ActualizarAsync(id.ToString(), pelicula);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PeliculasController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PeliculasController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
