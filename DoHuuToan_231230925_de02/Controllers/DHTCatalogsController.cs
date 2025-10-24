using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoHuuToan_231230925_de02.Models;

namespace DoHuuToan_231230925_de02.Controllers
{
    public class DHTCatalogsController : Controller
    {
        private readonly AppDbContext _context;

        public DHTCatalogsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DHTCatalogs
        public async Task<IActionResult> Index()
        {
            return View(await _context.HvtCatalogs.ToListAsync());
        }

        // GET: DHTCatalogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dHTCatalog = await _context.HvtCatalogs
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (dHTCatalog == null)
            {
                return NotFound();
            }

            return View(dHTCatalog);
        }

        // GET: DHTCatalogs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DHTCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] DHTCatalog dHTCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dHTCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dHTCatalog);
        }

        // GET: DHTCatalogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dHTCatalog = await _context.HvtCatalogs.FindAsync(id);
            if (dHTCatalog == null)
            {
                return NotFound();
            }
            return View(dHTCatalog);
        }

        // POST: DHTCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] DHTCatalog dHTCatalog)
        {
            if (id != dHTCatalog.hvtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dHTCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DHTCatalogExists(dHTCatalog.hvtId))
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
            return View(dHTCatalog);
        }

        // GET: DHTCatalogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dHTCatalog = await _context.HvtCatalogs
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (dHTCatalog == null)
            {
                return NotFound();
            }

            return View(dHTCatalog);
        }

        // POST: DHTCatalogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dHTCatalog = await _context.HvtCatalogs.FindAsync(id);
            if (dHTCatalog != null)
            {
                _context.HvtCatalogs.Remove(dHTCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DHTCatalogExists(int id)
        {
            return _context.HvtCatalogs.Any(e => e.hvtId == id);
        }
    }
}
