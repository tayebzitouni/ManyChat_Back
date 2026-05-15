using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    public class SetupButtonCommandHandler
        : IRequestHandler<SetupButtonCommand, ResponseDto<ButtonPageDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SetupButtonCommandHandler> _logger;
        private readonly IFaceBookService _faceBookService;

        public SetupButtonCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<SetupButtonCommandHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        //public async Task<ResponseDto<ButtonPageDto>> Handle(
        //    SetupButtonCommand request,
        //    CancellationToken cancellationToken
        //)
        //{
        //    try
        //    {
        //        // check page id is valid
        //        var page = await _unitOfWork.FacebookPages.GetItemWithExs(p =>
        //            p.Id == request.PageId
        //        );
        //        if (page == null)
        //        {
        //            return new ResponseDto<ButtonPageDto>
        //            {
        //                IsSuccess = false,
        //                Message = "Page not found",
        //                StatusCode = 404,
        //            };
        //        }

        //        // check page access token is valid
        //        var pageAccessToken = page.AccessToken;
        //        if (string.IsNullOrEmpty(pageAccessToken))
        //        {
        //            return new ResponseDto<ButtonPageDto>
        //            {
        //                IsSuccess = false,
        //                Message = "Page access token not found",
        //                StatusCode = 404,
        //            };
        //        }

        //        // save button payload in database
        //        var payLoad = Guid.NewGuid().ToString();
        //        var result = await _faceBookService.SetupButton(
        //            pageAccessToken,
        //            page.PageId,
        //            new SetupButtonDto { get_started = new GetStartedDto { Payload = payLoad } }
        //        );

        //        if (!result)
        //        {
        //            return new ResponseDto<ButtonPageDto>
        //            {
        //                IsSuccess = false,
        //                Message = "Error setting up button",
        //                StatusCode = 500,
        //            };
        //        }
        //        var AllButtonPages = await _unitOfWork.ButtonPages.GetItemsWithExs(b =>
        //            b.PageId == request.PageId
        //        );
        //        if (AllButtonPages.Count > 0)
        //        {
        //            AllButtonPages.ForEach(b => b.IsActive = false);
        //            var resultUpdate = _unitOfWork.ButtonPages.UpdateItemsList(AllButtonPages);
        //            if (!resultUpdate.IsSuccess)
        //            {
        //                return new ResponseDto<ButtonPageDto>
        //                {
        //                    IsSuccess = false,
        //                    Message = "Error updating button pages",
        //                    StatusCode = 500,
        //                };
        //            }
        //        }

        //        // save button payload in database
        //        var buttonPage = new ButtonPage
        //        {
        //            Payload = payLoad,
        //            Title = request.Title,
        //            PageId = request.PageId,
        //            IsActive = true,
        //        };
        //        var resultButtonPage = await _unitOfWork.ButtonPages.CreateItemAsync(buttonPage);
        //        if (!resultButtonPage.IsSuccess)
        //        {
        //            return new ResponseDto<ButtonPageDto>
        //            {
        //                IsSuccess = false,
        //                Message = "Error saving button payload in database",
        //                StatusCode = 500,
        //            };
        //        }
        //        await _unitOfWork.SaveChangesAsync();

        //        return new ResponseDto<ButtonPageDto>
        //        {
        //            IsSuccess = true,
        //            Message = "Button setup successfully",
        //            StatusCode = 200,
        //            Data = _mapper.Map<ButtonPageDto>(buttonPage),
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error setting up button", ex.Message);
        //        return new ResponseDto<ButtonPageDto>
        //        {
        //            IsSuccess = false,
        //            Message = "Error setting up button",
        //            StatusCode = 500,
        //        };
        //    }
        //}

        public async Task<ResponseDto<ButtonPageDto>> Handle(
    SetupButtonCommand request,
    CancellationToken cancellationToken
)
        {
            try
            {
                var page = await _unitOfWork.FacebookPages.GetItemWithExs(p => p.Id == request.PageId);
                if (page == null)
                    return new ResponseDto<ButtonPageDto> { IsSuccess = false, Message = "Page not found", StatusCode = 404 };

                var pageAccessToken = page.AccessToken;
                if (string.IsNullOrEmpty(pageAccessToken))
                    return new ResponseDto<ButtonPageDto> { IsSuccess = false, Message = "Page access token not found", StatusCode = 404 };

                // ?? ??????? ?? ??? Messenger
                var setupButtonDto = new SetupButtonDto
                {
                    persistent_menu = new[]
                    {
                new {
                    locale = "default",
                    composer_input_disabled = false,
                    call_to_actions = new[]
                    {
                        new {
                            type = "postback",
                            title = "?? ????? ?????????",
                            payload = "USER_ENABLE_NOTIFICATION"
                        }
                    }
                }
            }
                };

                var result = await _faceBookService.SetupButton(
                    pageAccessToken,
                    page.PageId,
                    setupButtonDto
                );

                if (!result)
                {
                    return new ResponseDto<ButtonPageDto>
                    {
                        IsSuccess = false,
                        Message = "Error setting up persistent menu",
                        StatusCode = 500,
                    };
                }

                return new ResponseDto<ButtonPageDto>
                {
                    IsSuccess = true,
                    Message = "Persistent menu setup successfully",
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up persistent menu");
                return new ResponseDto<ButtonPageDto>
                {
                    IsSuccess = false,
                    Message = "Internal server error",
                    StatusCode = 500,
                };
            }
        }
    }
    }

