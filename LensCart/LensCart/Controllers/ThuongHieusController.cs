
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class ThuongHieusController : Controller
{
    private readonly ApplicationDbContext _context;

    public ThuongHieusController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: THUONGHIEUS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ThuongHieus.ToListAsync());
    }

    // GET: THUONGHIEUS/Details/5
    public async Task<IActionResult> Details(int? mathuonghieu)
    {
        if (mathuonghieu == null)
        {
            return NotFound();
        }

        var thuonghieu = await _context.ThuongHieus
            .FirstOrDefaultAsync(m => m.maThuongHieu == mathuonghieu);
        if (thuonghieu == null)
        {
            return NotFound();
        }

        return View(thuonghieu);
    }

    // GET: THUONGHIEUS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: THUONGHIEUS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maThuongHieu,tenThuongHieu,quocGia")] ThuongHieu thuonghieu)
    {
        if (ModelState.IsValid)
        {
            _context.Add(thuonghieu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(thuonghieu);
    }

    // GET: THUONGHIEUS/Edit/5
    public async Task<IActionResult> Edit(int? mathuonghieu)
    {
        if (mathuonghieu == null)
        {
            return NotFound();
        }

        var thuonghieu = await _context.ThuongHieus.FindAsync(mathuonghieu);
        if (thuonghieu == null)
        {
            return NotFound();
        }
        return View(thuonghieu);
    }

    // POST: THUONGHIEUS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mathuonghieu, [Bind("maThuongHieu,tenThuongHieu,quocGia")] ThuongHieu thuonghieu)
    {
        if (mathuonghieu != thuonghieu.maThuongHieu)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(thuonghieu);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ThuongHieuExists(thuonghieu.maThuongHieu))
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
        return View(thuonghieu);
    }

    // GET: THUONGHIEUS/Delete/5
    public async Task<IActionResult> Delete(int? mathuonghieu)
    {
        if (mathuonghieu == null)
        {
            return NotFound();
        }

        var thuonghieu = await _context.ThuongHieus
            .FirstOrDefaultAsync(m => m.maThuongHieu == mathuonghieu);
        if (thuonghieu == null)
        {
            return NotFound();
        }

        return View(thuonghieu);
    }

    // POST: THUONGHIEUS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mathuonghieu)
    {
        var thuonghieu = await _context.ThuongHieus.FindAsync(mathuonghieu);
        if (thuonghieu != null)
        {
            _context.ThuongHieus.Remove(thuonghieu);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ThuongHieuExists(int? mathuonghieu)
    {
        return _context.ThuongHieus.Any(e => e.maThuongHieu == mathuonghieu);
    }
}
