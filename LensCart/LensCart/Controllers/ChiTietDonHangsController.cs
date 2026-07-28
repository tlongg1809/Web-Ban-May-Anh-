
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LensCart.Models;
using LensCart.Data;

public class ChiTietDonHangsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChiTietDonHangsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CHITIETDONHANGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ChiTietDonHangs.ToListAsync());
    }

    // GET: CHITIETDONHANGS/Details/5
    public async Task<IActionResult> Details(int? machitietdonhang)
    {
        if (machitietdonhang == null)
        {
            return NotFound();
        }

        var chitietdonhang = await _context.ChiTietDonHangs
            .FirstOrDefaultAsync(m => m.maChiTietDonHang == machitietdonhang);
        if (chitietdonhang == null)
        {
            return NotFound();
        }

        return View(chitietdonhang);
    }

    // GET: CHITIETDONHANGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CHITIETDONHANGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("maChiTietDonHang,maDonHang,maSanPham,soLuong,thanhTien,donGia")] ChiTietDonHang chitietdonhang)
    {
        if (ModelState.IsValid)
        {
            _context.Add(chitietdonhang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(chitietdonhang);
    }

    // GET: CHITIETDONHANGS/Edit/5
    public async Task<IActionResult> Edit(int? machitietdonhang)
    {
        if (machitietdonhang == null)
        {
            return NotFound();
        }

        var chitietdonhang = await _context.ChiTietDonHangs.FindAsync(machitietdonhang);
        if (chitietdonhang == null)
        {
            return NotFound();
        }
        return View(chitietdonhang);
    }

    // POST: CHITIETDONHANGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? machitietdonhang, [Bind("maChiTietDonHang,maDonHang,maSanPham,soLuong,thanhTien,donGia")] ChiTietDonHang chitietdonhang)
    {
        if (machitietdonhang != chitietdonhang.maChiTietDonHang)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(chitietdonhang);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChiTietDonHangExists(chitietdonhang.maChiTietDonHang))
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
        return View(chitietdonhang);
    }

    // GET: CHITIETDONHANGS/Delete/5
    public async Task<IActionResult> Delete(int? machitietdonhang)
    {
        if (machitietdonhang == null)
        {
            return NotFound();
        }

        var chitietdonhang = await _context.ChiTietDonHangs
            .FirstOrDefaultAsync(m => m.maChiTietDonHang == machitietdonhang);
        if (chitietdonhang == null)
        {
            return NotFound();
        }

        return View(chitietdonhang);
    }

    // POST: CHITIETDONHANGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? machitietdonhang)
    {
        var chitietdonhang = await _context.ChiTietDonHangs.FindAsync(machitietdonhang);
        if (chitietdonhang != null)
        {
            _context.ChiTietDonHangs.Remove(chitietdonhang);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ChiTietDonHangExists(int? machitietdonhang)
    {
        return _context.ChiTietDonHangs.Any(e => e.maChiTietDonHang == machitietdonhang);
    }
}
