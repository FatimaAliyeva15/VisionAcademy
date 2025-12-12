using Business.Services.Abstracts;
using Business.Services.Concrates;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace VisionAcademy.Controllers
{
    public class BlogPostController
    {
        IBlogPostService _service = new BlogPostService();

        public void AddBlogPost()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter content: ");
            string content = Console.ReadLine();
            Console.Write("Enter author: ");
            string author = Console.ReadLine();
            Console.WriteLine("Enter pusblishedAt: ");
            DateTime publishedAt = DateTime.Now;

            BlogPost blogPost = new BlogPost
            {
                Title = title,
                Content = content,
                Author = author,
                PublishedAd = publishedAt
            };

            _service.AddBlogPost(blogPost);
        }

        public void DeleteBlogPost()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            _service.DeleteBlogPost(id);
        }

        public void UpdateBlogPost()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter content: ");
            string content = Console.ReadLine();
            Console.Write("Enter author: ");
            string author = Console.ReadLine();
            Console.WriteLine("Enter pusblishedAt: ");
            DateTime publishedAt = DateTime.Now;

            BlogPost blogPost = new BlogPost
            {
                Title = title,
                Content = content,
                Author = author,
                PublishedAd = publishedAt
            };

            _service.UpdateBlogPost(id, blogPost);
        }

        public void GetBlogPost()
        {
            string idStr = "";
            int id;

            do
            {
                Console.Write("Enter id: ");
                idStr = Console.ReadLine();
            } while (!int.TryParse(idStr, out id));

            var blogPost = _service.GetBlogPost(x => x.Id == id);
            Console.WriteLine($"{blogPost.Id}-{blogPost.Title}-{blogPost.Content}-{blogPost.Author}-{blogPost.PublishedAd}");
        }

        public void GetAllBlogPosts()
        {
            foreach (var blogPost in _service.GetAllBlogPosts(null))
            {
                Console.WriteLine($"{blogPost.Id}-{blogPost.Title}-{blogPost.Content}-{blogPost.Author}-{blogPost.PublishedAd}");
            }
        }
    }
}
