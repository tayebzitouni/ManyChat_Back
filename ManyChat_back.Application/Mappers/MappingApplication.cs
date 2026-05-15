using System.Net.Mail;
using AutoMapper;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Commands.ContactUsCommands;
using ManyChat_back.Application.Commands.KeywordReplyCommands;
using ManyChat_back.Application.Commands.MessageCommands;
using ManyChat_back.Application.Commands.RateCommands;
using ManyChat_back.Application.Commands.SubscriberCommands;
using ManyChat_back.Application.DTOS.BroadcastDtos;
using ManyChat_back.Application.DTOS.ContactUsDtos;
using ManyChat_back.Application.DTOS.DiscountDtos;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.DTOS.SharedDtos.FaceBookDtos;
using ManyChat_back.Application.DTOS.SubscriberDtos;
using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Core.Entities;

namespace ManyChat_back.Application.Mappers
{
    public class MappingApplication : Profile
    {
        public MappingApplication()
        {
            CreateMap<LoginDto, LoginCommand>().ReverseMap();

            CreateMap<CreateKeywordReplyCommand, KeywordReply>()
                .ForMember(dest => dest.ReplyText, opt => opt.MapFrom(src => src.Reply));

            CreateMap<ContactUs, ContactUsGetDto>().ReverseMap();
            CreateMap<CreateContactUsCommand, ContactUs>();
            CreateMap<ContactUsCreateDto, ContactUs>();
            CreateMap<ContactUsUpdateDto, ContactUs>();

            CreateMap<Rate, RateGetDto>().ReverseMap();
            CreateMap<CreateRateCommand, Rate>();
            CreateMap<RateCreateDto, Rate>();
            CreateMap<RateUpdateDto, Rate>();

            CreateMap<KeywordReply, KeywordReplyGetDto>();

            CreateMap<CreateSubscriberCommand, Subscriber>()
                .ForMember(dest => dest.PageId, opt => opt.MapFrom(src => src.FacebookPageId))
                                .ForMember(dest => dest.NotificationEnabled, opt => opt.MapFrom(src => false))

                                                .ForMember(dest => dest.LastInteractionAt, opt => opt.MapFrom(src => DateTime.Now))

                .ForMember(
                    dest => dest.FacebookUserId,
                    opt => opt.MapFrom(src => Guid.NewGuid().ToString())
                ); // generate ID for example

            CreateMap<CreateMessageCommand, Message>()
                .ForMember(dest => dest.PageId, opt => opt.MapFrom(src => src.FacebookPageId))
                .ForMember(dest => dest.SentAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Post, DTOS.PostsDtos.PostGetDto>();
            CreateMap<PostCreateDto, Post>()
                .ForMember(d => d.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.UpdatedAt, opt => opt.Ignore());

            CreateMap<PostUpdateDto, Post>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null)); // only map non-null

            CreateMap<Core.Entities.Post, PostGetDto>().ReverseMap();
            CreateMap<PostCreateDto, Core.Entities.Post>();
            CreateMap<PostCreateDto, Post>();
            CreateMap<Post, PostGetDto>();

            // Entity → DTO
            CreateMap<Message, MessageGetDto>();

            // Map Entity → GetDto
            CreateMap<Subscriber, SubscriberGetDto>()
              .ForMember(dest => dest.LastInteractionAt, opt => opt.MapFrom(src => src.LastInteractionAt))
            .ForMember(dest => dest.NotificationEnabled, opt => opt.MapFrom(src => src.NotificationEnabled));
            // 📌 FacebookPage
            CreateMap<FacebookPage, FacebookPageGetDto>().ReverseMap();
            CreateMap<FacebookPageCreateDto, FacebookPage>();
            CreateMap<FacebookPageUpdateDto, FacebookPage>();
            CreateMap<FacebookPageDto, FacebookPage>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PageId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PageName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.AccessToken, opt => opt.MapFrom(src => src.Access_Token))
                .ForMember(
                    dest => dest.PictureUrl,
                    opt => opt.MapFrom(src => src.Picture != null ? src.Picture.Data.Url : null)
                )
                .ForMember(
                    dest => dest.PictureHeight,
                    opt => opt.MapFrom(src => src.Picture != null ? src.Picture.Data.Height : 0)
                )
                .ForMember(
                    dest => dest.PictureWidth,
                    opt => opt.MapFrom(src => src.Picture != null ? src.Picture.Data.Width : 0)
                )
                .ForMember(dest => dest.FanCount, opt => opt.MapFrom(src => src.Fan_Count))
                .ForMember(dest => dest.IsVerified, opt => opt.MapFrom(src => src.Is_Verified))
                .ReverseMap();

            CreateMap<FacebookPageDto, FacebookPageGetDto>()
                .ForMember(dest => dest.PageId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PageName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)) // Default to active
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PageId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PageName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true)) // Default to active
                .ForMember(dest => dest.Id, opt => opt.Ignore()); // DB-generated

            // 📌 Subscriber
            CreateMap<Subscriber, SubscriberGetDto>().ReverseMap()
            .ForMember(dest => dest.LastInteractionAt, opt => opt.MapFrom(src => src.LastInteractionAt))
            .ForMember(dest => dest.NotificationEnabled, opt => opt.MapFrom(src => src.NotificationEnabled));

            CreateMap<SubscriberCreateDto, Subscriber>();
            CreateMap<SubscriberUpdateDto, Subscriber>();

            CreateMap<MainClientCreateDto, MainClient>();
            CreateMap<MainClient, MainClientGetDto>();

            // 📌 Message
            CreateMap<Message, MessageGetDto>().ReverseMap();
            CreateMap<MessageCreateDto, Message>();
            CreateMap<MessageUpdateDto, Message>();

            // 📌 Broadcast
            CreateMap<Broadcast, BroadcastGetDto>().ReverseMap();
            CreateMap<BroadcastCreateDto, Broadcast>();

            // 📌 KeywordReply
            CreateMap<KeywordReply, KeywordReplyGetDto>().ReverseMap();
            CreateMap<KeywordReplyCreateDto, KeywordReply>();
            CreateMap<KeywordReplyUpdateDto, KeywordReply>();

            // 📌 ApplicationUser
            CreateMap<ApplicationUser, BasicDataUserDto>().ReverseMap();
            CreateMap<ApplicationUser, UserDto>().ReverseMap();

            // ✅ Map MainClient <-> MainClientGetDto
            CreateMap<MainClient, MainClientGetDto>().ReverseMap();

            // ✅ Map ApplicationUser <-> UserDto (with nested MainClient)
            CreateMap<ApplicationUser, UserDto>()
                .ForMember(dest => dest.MainClientGetDto, opt => opt.MapFrom(src => src.MainClient))
                .ReverseMap();

            // 📌 ApplicationUser
            CreateMap<ApplicationUser, BasicDataUserDto>().ReverseMap();
            CreateMap<ApplicationUser, UserDto>().ReverseMap();
            // usetname
            CreateMap<CreateUserCommand, ApplicationUser>()
                .ForMember(
                    e => e.UserName,
                    o => o.MapFrom(c => new MailAddress(c.Email ?? "").User)
                );

            // 📌 ApplicationUser
            CreateMap<ApplicationUser, BasicDataUserDto>().ReverseMap();
            CreateMap<ApplicationUser, UserDto>().ReverseMap();
            // CreateUserCommand to ApplicationUser
            CreateMap<CreateUserCommand, ApplicationUser>()
                .ForMember(
                    e => e.UserName,
                    opt => opt.MapFrom(src => new MailAddress(src.Email).User)
                );


            CreateMap<PostCreateDto, Post>()
    .ForMember(d => d.Id, opt => opt.Ignore())
    .ForMember(d => d.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
    .ForMember(d => d.UpdatedAt, opt => opt.Ignore())
    .ForMember(d => d.facebookPage, opt => opt.Ignore()) // important
    .ForMember(d => d.pagefacebookid, opt => opt.MapFrom(src => src.FacebookPageId)); // map FK

        }
    }
}
