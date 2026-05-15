using AutoMapper;
using ManyChat_back.Application.Commands.FaceBookCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    public class SetupPersistentMenuCommandHandler
        : IRequestHandler<SetupPersistentMenuCommand, ResponseDto<SetupPersistentMenuDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SetupPersistentMenuCommandHandler> _logger;
        private readonly IFaceBookService _faceBookService;

        public SetupPersistentMenuCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<SetupPersistentMenuCommandHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<SetupPersistentMenuDto>> Handle(
            SetupPersistentMenuCommand request,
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
                    return new ResponseDto<SetupPersistentMenuDto>
                    {
                        IsSuccess = false,
                        Message = "Page not found",
                        StatusCode = 404,
                    };
                }

                // check page access token is valid
                var pageAccessToken = page.AccessToken;
                if (string.IsNullOrEmpty(pageAccessToken))
                {
                    return new ResponseDto<SetupPersistentMenuDto>
                    {
                        IsSuccess = false,
                        Message = "Page access token not found",
                        StatusCode = 404,
                    };
                }

                var result = await _faceBookService.SetupPersistentMenu(
                    pageAccessToken,
                    request.PageId,
                    request.PersistentMenu
                );

                if (!result)
                {
                    return new ResponseDto<SetupPersistentMenuDto>
                    {
                        IsSuccess = false,
                        Message = "Error setting up persistent menu",
                        StatusCode = 500,
                    };
                }

                return new ResponseDto<SetupPersistentMenuDto>
                {
                    IsSuccess = true,
                    Message = "Persistent menu setup successfully",
                    StatusCode = 200,
                    Data = request.PersistentMenu,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up persistent menu", ex.Message);
                return new ResponseDto<SetupPersistentMenuDto>
                {
                    IsSuccess = false,
                    Message = "Error setting up persistent menu",
                    StatusCode = 500,
                };
            }
        }
    }
}
