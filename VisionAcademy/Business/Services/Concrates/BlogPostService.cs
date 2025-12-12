using Business.Services.Abstracts;
using Core.Models;
using Core.RepositoryAbstract;
using Data.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Services.Concrates
{
    public class BlogPostService : IBlogPostService
    {
        IBlogPostRepository _repository = new BlogPostRepository();

        public void AddBlogPost(BlogPost blogPost)
        {
            if (!_repository.GetAll(null).Any(x => x.Title == blogPost.Title))
            {
                _repository.Add(blogPost);
                _repository.Commit();
            }
        }

        public void DeleteBlogPost(int id)
        {
            var blogPost = _repository.Get(x => x.Id == id);
            if (blogPost == null) throw new NullReferenceException();

            _repository.Delete(blogPost);
            _repository.Commit();
        }

        public List<BlogPost> GetAllBlogPosts(Func<BlogPost, bool>? predicate)
        {
            return _repository.GetAll(predicate);
        }

        public BlogPost GetBlogPost(Func<BlogPost, bool>? predicate)
        {
            return _repository.Get(predicate);
        }

        public void UpdateBlogPost(int id, BlogPost blogPost)
        {
            var oldBlogPost = _repository.Get(x => x.Id == id);

            if (oldBlogPost == null) throw new NullReferenceException();

            if (!_repository.GetAll(null).Any(x => x.Title == blogPost.Title))
            {
                oldBlogPost.Title = blogPost.Title;
                oldBlogPost.Author = blogPost.Author;
                oldBlogPost.Content = blogPost.Content;
                oldBlogPost.PublishedAd = blogPost.PublishedAd;
                _repository.Commit();
            }
        }
    }
}
