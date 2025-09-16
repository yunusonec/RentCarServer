using FluentValidation;
using RentCarServer.Application.Services;
using RentCarServer.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.MediatR;
using TS.Result;

namespace RentCarServer.Application.Auth
{
    public sealed record LoginCommand(
        string EmailOrUserName,
        string Password) : IRequest<Result<string>>;

    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.EmailOrUserName)
                .NotEmpty().WithMessage("Kullanıcı adı veya email boş olamaz")
                .MaximumLength(100).WithMessage("Kullanıcı adı veya email en fazla 100 karakter olabilir");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş olamaz")
                //.MinimumLength(6).WithMessage("Şifre en az 6 karakter olabilir")
                .MaximumLength(50).WithMessage("Şifre en fazla 50 karakter olabilir");
        }
    }

    public sealed class LoginCommandHandler(
        IUserRepository userRepository,
        IJwtProvider jwtProvider) : IRequestHandler<LoginCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository
                .FirstOrDefaultAsync(p =>
                p.Email.Value == request.EmailOrUserName
                || p.UserName.Value == request.EmailOrUserName);

            if(user is null)
            {
                return Result<string>.Failure("Kullanıcı adı veya şifre hatalı");
            }

            var checkPassword = user.VerifyPasswordHash(request.Password);

            if(!checkPassword)
            {
                return Result<string>.Failure("Kullanıcı adı veya şifre hatalı");
            }

            var token = jwtProvider.CreateToken(user);

            return token;
        }
    }

}
