using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExoAspNet2.Models;

public class Post
{
  public int Id { get; set; }
  [Required(ErrorMessage = "Le titre est requis")]
  
  [StringLength(100, MinimumLength = 5, ErrorMessage = "Le titre doit comporter min 5 et maximum 100 caractères")]
  public string Title { get; set; } = string.Empty;
  
  [Required(ErrorMessage = "Le contenu est obligatoire")]
  public string Body { get; set; } = string.Empty;
  
  [Display(Name = "Utilisateur")]
  public int UserId { get; set; }
}