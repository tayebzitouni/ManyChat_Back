using AutoMapper;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.AuthHandlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthModel>
    {
        private readonly ILogger<LoginCommandHandler> _logger;
        private IUnitOfWork _unitOfWork { get; set; }

        private IMapper _mapper { get; set; }

        private IAuthRepository _authRepository { get; set; }

        public LoginCommandHandler(
            ILogger<LoginCommandHandler> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAuthRepository authRepository
        )
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authRepository = authRepository;
        }

        public async Task<AuthModel> Handle(
            LoginCommand request,
            CancellationToken cancellationToken
        )
        {
            var loginDto = _mapper.Map<LoginDto>(request);

            var authModel = await _authRepository.LoginAsync(loginDto);

            return authModel;
        }
    }
}
