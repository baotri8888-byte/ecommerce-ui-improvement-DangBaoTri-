namespace _89244020115_DangBaoTri.Models;

// Bảng nối: một phim có nhiều thể loại, một thể loại có nhiều phim
public class MovieGenre
{
    public int MovieID { get; set; }
    public virtual Movie Movie { get; set; }

    public int GenreID { get; set; }
    public virtual Genre Genre { get; set; }
}
