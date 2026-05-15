using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    public class SetupGreetingTextCommandHandler
        : IRequestHandler<SetupGreetingTextCommand, ResponseDto<SetupGreetingTextDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SetupGreetingTextCommandHandler> _logger;

        // face book service
        private readonly IFaceBookService _faceBookService;

        public SetupGreetingTextCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<SetupGreetingTextCommandHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<SetupGreetingTextDto>> Handle(
            SetupGreetingTextCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                // check page id is valid
                var page = await _unitOfWork.FacebookPages.GetItemWithExs(p =>
                    p.PageId == request.PageId
                );
                if (page == null)
                {
                    return new ResponseDto<SetupGreetingTextDto>
                    {
                        IsSuccess = false,
                        Message = "Page not found",
                        StatusCode = 404,
                    };
                }

                var pageAccessToken = page.AccessToken;


                if (string.IsNullOrEmpty(pageAccessToken))
                {
                    return new ResponseDto<SetupGreetingTextDto>
                    {
                        IsSuccess = false,
                        Message = "Page access token not found",
                        StatusCode = 404,
                    };
                }


                // check page access token is valid

                if (string.IsNullOrEmpty(pageAccessToken))
                {
                    return new ResponseDto<SetupGreetingTextDto>
                    {
                        IsSuccess = false,
                        Message = "Page access token not found",
                        StatusCode = 404,
                    };
                }

                var greetingTextDto = new SetupGreetingTextDto
                {
                    Locale = request.Locale,
                    Text = request.Text,
                    PageId = request.PageId,
                };
                // create greeting text dto
                var result = await _faceBookService.SetupGreetingText(
                    pageAccessToken,
                    request.PageId,
                    greetingTextDto
                );
                if (!result)
                {
                    return new ResponseDto<SetupGreetingTextDto>
                    {
                        IsSuccess = false,
                        Message = "Error setting up greeting text",
                        StatusCode = 500,
                    };
                }
                return new ResponseDto<SetupGreetingTextDto>
                {
                    IsSuccess = true,
                    Message = "Greeting text setup successfully",
                    StatusCode = 200,
                    Data = greetingTextDto,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up greeting text", ex.Message);
                return new ResponseDto<SetupGreetingTextDto>
                {
                    IsSuccess = false,
                    Message = "Error setting up greeting text",
                    StatusCode = 500,
                };
            }
        }
    }
}

