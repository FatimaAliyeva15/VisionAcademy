using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Business.Services.Abstracts
{
    public interface IBlogPostService
    {
        void AddBlogPost(BlogPost blogPost);
        void DeleteBlogPost(int id);
        void UpdateBlogPost(int id, BlogPost blogPost);
        BlogPost GetBlogPost(Func<BlogPost, bool>? predicate);
        List<BlogPost> GetAllBlogPosts(Func<BlogPost, bool>? predicate);
    }
}
