using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    //public class CreatePostHandler : IRequestHandler<CreatePostCommand, PostGetDto>
    //{
    //    private readonly AppDbContext _db;
    //    public CreatePostHandler(AppDbContext db) => _db = db;

    //    public async Task<PostDto> Handle(CreatePostCommand request, CancellationToken ct)
    //    {
    //        // Basic validation (or use FluentValidation)
    //        if (string.IsNullOrWhiteSpace(request.Post.Title))
    //            throw new ArgumentException("Title required");

    //        var post = new Post
    //        {
    //            Title = request.Post.Title,
    //            Body = request.Post.Body,
    //            AuthorId = request.Post.AuthorId,
    //            Status = request.Post.Status ?? "draft"
    //        };

    //        _db.Posts.Add(post);
    //        await _db.SaveChangesAsync(ct);

    //        // Optional: publish domain event here (PostCreatedEvent)

    //        return new PostDto
    //        {
    //            Id = post.Id,
    //            Title = post.Title,
    //            Body = post.Body,
    //            AuthorId = post.AuthorId,
    //            CreatedAt = post.CreatedAt,
    //            Status = post.Status
    //        };
    //    }
    //}
}
