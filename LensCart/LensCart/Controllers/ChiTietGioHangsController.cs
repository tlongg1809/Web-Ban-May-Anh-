
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class ChiTietGioHangsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChiTietGioHangsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CHITIETGIOHANGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ChiTietGioHangs.ToListAsync());
    }

    // GET: CHITIETGIOHANGS/Details/5
    public async Task<IActionResult> Details(int? machitietgiohang)
    {
        if (machitietgiohang == null)
        {
            return NotFound();
        }

        var chitietgiohang = await _context.ChiTietGioHangs
            .FirstOrDefaultAsync(m => m.maChiTietGioHang == machitietgiohang);
        if (chitietgiohang == null)
        {
            return NotFound();
        }

        return View(chitietgiohang);
    }

    // GET: CHITIETGIOHANGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CHITIETGIOHANGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maChiTietGioHang,maGioHang,maSanPham,soLuong,donGia,thanhTien")] ChiTietGioHang chitietgiohang)
    {
        if (ModelState.IsValid)
        {
            _context.Add(chitietgiohang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(chitietgiohang);
    }

    // GET: CHITIETGIOHANGS/Edit/5
    public async Task<IActionResult> Edit(int? machitietgiohang)
    {
        if (machitietgiohang == null)
        {
            return NotFound();
        }

        var chitietgiohang = await _context.ChiTietGioHangs.FindAsync(machitietgiohang);
        if (chitietgiohang == null)
        {
            return NotFound();
        }
        return View(chitietgiohang);
    }

    // POST: CHITIETGIOHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? machitietgiohang, [Bind("maChiTietGioHang,maGioHang,maSanPham,soLuong,donGia,thanhTien")] ChiTietGioHang chitietgiohang)
    {
        if (machitietgiohang != chitietgiohang.maChiTietGioHang)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(chitietgiohang);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChiTietGioHangExists(chitietgiohang.maChiTietGioHang))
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
        return View(chitietgiohang);
    }

    // GET: CHITIETGIOHANGS/Delete/5
    public async Task<IActionResult> Delete(int? machitietgiohang)
    {
        if (machitietgiohang == null)
        {
            return NotFound();
        }

        var chitietgiohang = await _context.ChiTietGioHangs
            .FirstOrDefaultAsync(m => m.maChiTietGioHang == machitietgiohang);
        if (chitietgiohang == null)
        {
            return NotFound();
        }

        return View(chitietgiohang);
    }

    // POST: CHITIETGIOHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? machitietgiohang)
    {
        var chitietgiohang = await _context.ChiTietGioHangs.FindAsync(machitietgiohang);
        if (chitietgiohang != null)
        {
            _context.ChiTietGioHangs.Remove(chitietgiohang);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ChiTietGioHangExists(int? machitietgiohang)
    {
        return _context.ChiTietGioHangs.Any(e => e.maChiTietGioHang == machitietgiohang);
    }
}
