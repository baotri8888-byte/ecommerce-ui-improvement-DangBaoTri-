using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _89244020115_DangBaoTri.Data;
using _89244020115_DangBaoTri.Extension;
using _89244020115_DangBaoTri.Models;

namespace _89244020115_DangBaoTri.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        // GET: Movies?q=...&genreId=...&country=...&year=...&sort=...
        public async Task<IActionResult> Index(string q, int? genreId, string country, int? year, string sort)
        {
            var query = _context.Movies
                .Include(m => m.GenreObj)
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(m => m.Title.Contains(q));
            }
            if (genreId.HasValue)
            {
                // Phim khớp nếu là thể loại chính HOẶC nằm trong các thể loại khác
                var gid = genreId.Value;
                query = query.Where(m => m.GenreID == gid || m.MovieGenres.Any(mg => mg.GenreID == gid));
            }
            if (!string.IsNullOrWhiteSpace(country))
            {
                query = query.Where(m => m.Country == country);
            }
            if (year.HasValue)
            {
                var y = year.Value;
                query = query.Where(m => m.ReleaseDate.Year == y);
            }

            query = sort switch
            {
                "price_asc" => query.OrderBy(m => m.Price),
                "price_desc" => query.OrderByDescending(m => m.Price),
                "rated" => query.OrderByDescending(m => m.Rated),
                "title" => query.OrderBy(m => m.Title),
                _ => query.OrderByDescending(m => m.ID)
            };

            // Dữ liệu cho thanh bộ lọc
            ViewData["AllGenres"] = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewData["FilterCountries"] = await _context.Movies
                .Where(m => m.Country != null && m.Country != "")
                .Select(m => m.Country).Distinct().OrderBy(c => c).ToListAsync();
            ViewData["FilterYears"] = await _context.Movies
                .Select(m => m.ReleaseDate.Year).Distinct().OrderByDescending(v => v).ToListAsync();
            ViewData["FilterQ"] = q;
            ViewData["FilterGenre"] = genreId;
            ViewData["FilterCountry"] = country;
            ViewData["FilterYear"] = year;
            ViewData["FilterSort"] = sort;

            return View(await query.ToListAsync());
        }

        // GET: Movies/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Movies/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await FillFormListsAsync(null, null, null);
            return View();
        }

        // POST: Movies/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie, int[] extraGenreIds)
        {
            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
                // Các thể loại khác (một phim có thể thuộc nhiều thể loại)
                movie.MovieGenres = await BuildExtraGenresAsync(movie.GenreID, extraGenreIds);
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await FillFormListsAsync(movie.GenreID, movie.Country, extraGenreIds);
            return View(movie);
        }

        // GET: Movies/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            var selected = await _context.MovieGenres
                .Where(x => x.MovieID == movie.ID)
                .Select(x => x.GenreID)
                .ToListAsync();
            await FillFormListsAsync(movie.GenreID, movie.Country, selected);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie, int[] extraGenreIds)
        {
            if (id != movie.ID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/no-image.jpg";

                    _context.Update(movie);

                    // Cập nhật danh sách thể loại khác: xóa liên kết cũ, thêm liên kết mới
                    var oldLinks = await _context.MovieGenres.Where(x => x.MovieID == movie.ID).ToListAsync();
                    _context.MovieGenres.RemoveRange(oldLinks);
                    foreach (var link in await BuildExtraGenresAsync(movie.GenreID, extraGenreIds))
                    {
                        link.MovieID = movie.ID;
                        _context.MovieGenres.Add(link);
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await FillFormListsAsync(movie.GenreID, movie.Country, extraGenreIds);
            return View(movie);
        }

        // GET: Movies/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [Authorize(Roles = "Admin")]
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
            return _context.Movies.Any(e => e.ID == id);
        }

        // Danh sách quốc gia để chọn trong form Create/Edit
        private static readonly string[] CountryOptions =
        {
            "Mỹ", "Việt Nam", "Hàn Quốc", "Nhật Bản", "Trung Quốc", "Thái Lan",
            "Anh", "Pháp", "Ấn Độ", "Khác"
        };

        // Chuẩn bị dữ liệu cho dropdown/checkbox trong form Create/Edit
        private async Task FillFormListsAsync(int? genreId, string country, IEnumerable<int> selectedExtraGenreIds)
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", genreId);
            ViewData["AllGenres"] = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
            ViewData["Countries"] = new SelectList(CountryOptions, country);
            ViewData["SelectedGenreIds"] = (selectedExtraGenreIds ?? Enumerable.Empty<int>()).ToList();
        }

        // Tạo các liên kết thể loại khác (bỏ trùng và bỏ thể loại chính, chỉ nhận ID có thật)
        private async Task<List<MovieGenre>> BuildExtraGenresAsync(int? primaryGenreId, int[] ids)
        {
            var wanted = (ids ?? Array.Empty<int>())
                .Where(id => id != primaryGenreId)
                .Distinct()
                .ToList();
            if (wanted.Count == 0) return new List<MovieGenre>();

            var valid = await _context.Genres
                .Where(g => wanted.Contains(g.ID))
                .Select(g => g.ID)
                .ToListAsync();
            return valid.Select(id => new MovieGenre { GenreID = id }).ToList();
        }

        // ===== GIỎ HÀNG (Session) =====

        // GET: Movies/AddToCart/5  (Mua ngay: thêm vào giỏ rồi mở trang giỏ hàng)
        public ActionResult AddToCart(int id)
        {
            if (AddMovieToCart(id) == null)
            {
                return RedirectToAction("Index");
            }
            return View(HttpContext.Session.Get<HoaDon>("HoaDon"));
        }

        // POST: Movies/QuickAdd  (Thêm vào giỏ nhưng vẫn ở lại trang đang xem)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuickAdd(int id, string returnUrl)
        {
            var movie = AddMovieToCart(id);
            if (movie != null)
            {
                TempData["CartMessage"] = $"Đã thêm “{movie.Title}” vào giỏ hàng.";
            }
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        // Thêm 1 phim vào giỏ trong Session, trả về phim (null nếu không tồn tại)
        private Movie AddMovieToCart(int id)
        {
            var movie = _context.Movies.Include(m => m.GenreObj).Where(x => x.ID == id).FirstOrDefault();
            if (movie == null)
            {
                return null;
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return movie;
        }

        // GET: Movies/Cart  (xem giỏ hàng, không thêm sản phẩm nào)
        public ActionResult Cart()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            return View("AddToCart", hoaDon);
        }

        // GET: Movies/RemoveFromCart?maMovies=5
        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return RedirectToAction(nameof(Cart));
        }

        // GET: Movies/IncreaseQuantity?maMovie=5
        public ActionResult IncreaseQuantity(int maMovie)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovie);
            if (chiTietHoaDon != null)
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return RedirectToAction(nameof(Cart));
        }

        // GET: Movies/DecreaseQuantity?maMovie=5
        public ActionResult DecreaseQuantity(int maMovie)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovie);
            if (chiTietHoaDon != null)
            {
                chiTietHoaDon.SoLuong--;
                if (chiTietHoaDon.SoLuong <= 0)
                {
                    hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
                }
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return RedirectToAction(nameof(Cart));
        }

        // ===== CHECKOUT =====

        // GET: Movies/Checkout  (phải đăng nhập)
        [Authorize]
        public ActionResult Checkout()
        {
            // Gợi ý sẵn ngày giao dự kiến: 3 ngày sau
            return View(new ShippingDetail { ReleaseDate = DateTime.Today.AddDays(3), Email = User.Identity?.Name });
        }

        // POST: Movies/Checkout
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                // Không chọn ngày giao (giá trị mặc định 01/01/0001) thì dự kiến giao sau 3 ngày
                if (detail.ReleaseDate.Year < 2000)
                {
                    detail.ReleaseDate = DateTime.Today.AddDays(3);
                }

                // Lưu đơn hàng vào CSDL trên Somee
                var order = new HoaDon { NgayLap = DateTime.Now, TongTien = hoaDon.TongTien };
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = ct.MaMovie, SoLuong = ct.SoLuong });
                }
                _context.HoaDons.Add(order);
                _context.ShippingDetails.Add(detail);
                await _context.SaveChangesAsync();

                // Soạn nội dung email (HtmlEncode để tránh chèn mã HTML)
                Func<string, string> enc = System.Net.WebUtility.HtmlEncode;
                StringBuilder body = new StringBuilder()
                    .AppendLine("<p>A new order has been submitted</p><hr />")
                    .AppendLine("<p>Items:</p><ul>");
                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var subtotal = ct.MovieObj.Price * ct.SoLuong;
                    body.AppendLine($"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} (subtotal: {subtotal:N0})</li>");
                }
                body.AppendLine("</ul>")
                    .AppendLine($"<p>Total order value: {hoaDon.TongTien:N0}</p><hr />")
                    .AppendLine($"<p>Ship to:<br/>{enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");

                // Gửi email (không bắt buộc): lỗi hoặc chưa cấu hình thì bỏ qua, đơn hàng vẫn đã lưu
                var gmail = _config["Email:Address"];
                var appPassword = _config["Email:AppPassword"];
                if (!string.IsNullOrWhiteSpace(gmail) && !string.IsNullOrWhiteSpace(appPassword))
                {
                    try
                    {
                        await EmailServiceNew.SendMailGoogleSmtp(gmail, detail.Email, "New order submitted!",
                            body.ToString(), gmail, appPassword);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                HttpContext.Session.Remove("HoaDon");
                return View("CheckoutCompleted");
            }
            return View(detail);
        }
    }
}
