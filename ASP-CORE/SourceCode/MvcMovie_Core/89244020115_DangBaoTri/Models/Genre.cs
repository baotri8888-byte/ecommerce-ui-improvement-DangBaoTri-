using System.ComponentModel.DataAnnotations;

namespace _89244020115_DangBaoTri.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; }

    public virtual IList<Movie> Movies { get; set; }

    public virtual IList<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
}