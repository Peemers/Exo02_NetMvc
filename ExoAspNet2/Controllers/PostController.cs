using ExoAspNet2.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExoAspNet2.Controllers;

//methode static sinon la liste se vide a chaque changement de page
public class PostController : Controller
{
  private static List<Post> _allPosts = new List<Post>();

  private readonly string _apiUrl = "https://jsonplaceholder.typicode.com/posts";


  [HttpGet] // comme expliqué par Alex c'est pas obligé comme en backend de mettre [HTTP***] <- lisibilité plutot
  public async Task<IActionResult> Index(string? genre = null, bool isDescending = false)
  {
    if (_allPosts.Count == 0)
    {
      HttpClient client = new HttpClient();
      var response = await client.GetFromJsonAsync<List<Post>>(_apiUrl);
      _allPosts = response ?? new List<Post>();
    }

    IEnumerable<ExoAspNet2.Models.Post> posts = _allPosts;

    if (isDescending)
    {
      posts = posts.OrderByDescending(p => p.Id);
    }
    else
    {
      posts = posts.OrderBy(p => p.Id);
    }

    ViewBag.NextSortOrder = !isDescending;
    ViewBag.isDescending = isDescending;
    
    return View(posts);
  }

  [HttpGet] //page formulaire vide
  public IActionResult Create()
  {
    return View();
  }

  [HttpPost]
  public IActionResult Create(Post post)
  {
    if (ModelState.IsValid)
    {
      //Any: je verif si il y a un element au moins -> max: je recup la plus grande id +1 pour etre sur d'etre toujours "bon" en id.
      post.Id = _allPosts.Any() ? _allPosts.Max(p => p.Id) + 1 : 1; //si la liste est vide, je commence a 1.

      _allPosts.Insert(0, post); //insertion au dsebut de la liste pas a la fin

      return RedirectToAction(nameof(Index));
    }

    return View(post);
  }

  public IActionResult Details(int id)
  {
    var post = _allPosts.FirstOrDefault(p => p.Id == id); //le fameux FOD : premier element qui correspond a p.Id == id ....
    if (post == null)
    {
      return NotFound();
    }

    return View(post);
  }

  [HttpGet]
  public IActionResult Edit(int id)
  {
    var post = _allPosts.FirstOrDefault(p => p.Id == id);
    if (post == null)
    {
      return NotFound();
    }

    return View(post);
  }

  [HttpPost]
  public IActionResult Edit(int id, Post post)
  {
    if (id != post.Id)
    {
      return BadRequest();
    }

    if (ModelState.IsValid)
    {
      var existingPost = _allPosts.FirstOrDefault(p => p.Id == id);
      if (existingPost == null)
      {
        existingPost.Title = post.Title;
        existingPost.Body = post.Body;
        existingPost.UserId = post.UserId;
      }

      return RedirectToAction(nameof(Index));
    }

    return View(post);
  }

  [HttpGet]
  public IActionResult Delete(int id)
  {
    var post = _allPosts.FirstOrDefault(p => p.Id == id);
    if (post == null)
    {
      return NotFound();
    }

    return View(post);
  }

  [HttpPost, ActionName("Delete")] /*ActionName parceque en c# pas possible d'avoir 2 methodes identiques (param et nom) donc on lui confirme de la considerer
                                      comme la methode delete du formulaire*/ //merci gemini parceque ça voulait pas fonctionner.
  public IActionResult DeleteConfirmed(int id)
  {
    var post = _allPosts.FirstOrDefault(p => p.Id == id);
    if (post != null)
    {
      _allPosts.Remove(post);
    }

    return RedirectToAction(nameof(Index));
  }
}