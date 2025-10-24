using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NSP_231230871_de02.Models;

namespace NSP_231230871_de02.Controllers
{
    public class NspCatalogsController : Controller
    {
        private readonly NguyenSiPhuc231230871De02Context _context;

        public NspCatalogsController(NguyenSiPhuc231230871De02Context context)
        {
            _context = context;
        }

        // GET: NspCatalogs
        public async Task<IActionResult> nspIndex()
        {
            return View(await _context.NspCatalogs.ToListAsync());
        }

        // GET: NspCatalogs/Details/5
        public async Task<IActionResult> nspDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nspCatalog = await _context.NspCatalogs
                .FirstOrDefaultAsync(m => m.NspId == id);
            if (nspCatalog == null)
            {
                return NotFound();
            }

            return View(nspCatalog);
        }

        // GET: NspCatalogs/Create
        public IActionResult nspCreate()
        {
            return View();
        }

        // POST: NspCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nspCreate([Bind("NspId,NspCateName,NspCatePrice,NspCateQty,NspPicture,NspCateActive")] NspCatalog nspCatalog, IFormFile? HinhAnhFile)
        {
            if (ModelState.IsValid)
            {
                if (HinhAnhFile != null && HinhAnhFile.Length > 0)
                {
                    var fileName = Path.GetFileNameWithoutExtension(HinhAnhFile.FileName);
                    var extension = Path.GetExtension(HinhAnhFile.FileName);
                    var newFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newFileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await HinhAnhFile.CopyToAsync(stream);
                    }

                    nspCatalog.NspPicture = "/images/" + newFileName;
                }

                _context.Add(nspCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nspCatalog);
        }

        // GET: NspCatalogs/Edit/5
        public async Task<IActionResult> nspEdit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nspCatalog = await _context.NspCatalogs.FindAsync(id);
            if (nspCatalog == null)
            {
                return NotFound();
            }
            return View(nspCatalog);
        }

        // POST: NspCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nspEdit(int id, [Bind("NspId,NspCateName,NspCatePrice,NspCateQty,NspPicture,NspCateActive")] NspCatalog nspCatalog, IFormFile? HinhAnhFile)
        {
            if (id != nspCatalog.NspId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (HinhAnhFile != null && HinhAnhFile.Length > 0)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(HinhAnhFile.FileName);
                        var extension = Path.GetExtension(HinhAnhFile.FileName);
                        var newFileName = $"{fileName}_{DateTime.Now.Ticks}{extension}";
                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", newFileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await HinhAnhFile.CopyToAsync(stream);
                        }

                        nspCatalog.NspPicture = "/images/" + newFileName;
                    }
                    _context.Update(nspCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NspCatalogExists(nspCatalog.NspId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(nspIndex));
            }
            return View(nspCatalog);
        }

        // GET: NspCatalogs/Delete/5
        public async Task<IActionResult> nspDelete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nspCatalog = await _context.NspCatalogs
                .FirstOrDefaultAsync(m => m.NspId == id);
            if (nspCatalog == null)
            {
                return NotFound();
            }

            return View(nspCatalog);
        }

        // POST: NspCatalogs/Delete/5
        [HttpPost, ActionName("nspDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nspDeleteConfirmed(int id)
        {
            var nspCatalog = await _context.NspCatalogs.FindAsync(id);
            if (nspCatalog != null)
            {
                _context.NspCatalogs.Remove(nspCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(nspIndex));
        }

        private bool NspCatalogExists(int id)
        {
            return _context.NspCatalogs.Any(e => e.NspId == id);
        }
    }
}
