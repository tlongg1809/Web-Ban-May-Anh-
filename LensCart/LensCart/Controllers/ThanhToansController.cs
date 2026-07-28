
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class ThanhToansController : Controller
{
    private readonly ApplicationDbContext _context;

    public ThanhToansController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: THANHTOANS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ThanhToans.ToListAsync());
    }

    // GET: THANHTOANS/Details/5
    public async Task<IActionResult> Details(int? mathanhtoan)
    {
        if (mathanhtoan == null)
        {
            return NotFound();
        }

        var thanhtoan = await _context.ThanhToans
            .FirstOrDefaultAsync(m => m.maThanhToan == mathanhtoan);
        if (thanhtoan == null)
        {
            return NotFound();
        }

        return View(thanhtoan);
    }

    // GET: THANHTOANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: THANHTOANS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maThanhToan,maDonHang,phuongThuc,ngayThanhToan,soTien,trangThai")] ThanhToan thanhtoan)
    {
        if (ModelState.IsValid)
        {
            _context.Add(thanhtoan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(thanhtoan);
    }

    // GET: THANHTOANS/Edit/5
    public async Task<IActionResult> Edit(int? mathanhtoan)
    {
        if (mathanhtoan == null)
        {
            return NotFound();
        }

        var thanhtoan = await _context.ThanhToans.FindAsync(mathanhtoan);
        if (thanhtoan == null)
        {
            return NotFound();
        }
        return View(thanhtoan);
    }

    // POST: THANHTOANS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? mathanhtoan, [Bind("maThanhToan,maDonHang,phuongThuc,ngayThanhToan,soTien,trangThai")] ThanhToan thanhtoan)
    {
        if (mathanhtoan != thanhtoan.maThanhToan)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(thanhtoan);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ThanhToanExists(thanhtoan.maThanhToan))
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
        return View(thanhtoan);
    }

    // GET: THANHTOANS/Delete/5
    public async Task<IActionResult> Delete(int? mathanhtoan)
    {
        if (mathanhtoan == null)
        {
            return NotFound();
        }

        var thanhtoan = await _context.ThanhToans
            .FirstOrDefaultAsync(m => m.maThanhToan == mathanhtoan);
        if (thanhtoan == null)
        {
            return NotFound();
        }

        return View(thanhtoan);
    }

    // POST: THANHTOANS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? mathanhtoan)
    {
        var thanhtoan = await _context.ThanhToans.FindAsync(mathanhtoan);
        if (thanhtoan != null)
        {
            _context.ThanhToans.Remove(thanhtoan);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ThanhToanExists(int? mathanhtoan)
    {
        return _context.ThanhToans.Any(e => e.maThanhToan == mathanhtoan);
    }
}
