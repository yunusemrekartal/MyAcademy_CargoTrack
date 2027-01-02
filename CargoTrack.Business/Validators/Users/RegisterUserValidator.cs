using CargoTrack.DTO.DTOs.UserDTOs;
using FluentValidation;
namespace CargoTrack.Business.Validators.Users
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserDto>
    {
        public RegisterUserValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad boş bırakılamaz.");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad boş bırakılamaz.");
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Kullanıcı adı boş bırakılamaz.");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Mail boş bırakılamaz.").EmailAddress().WithMessage("Geçerli bir mail adresi giriniz.");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad boş bırakılamaz.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş bırakılamaz.");
            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Şifre tekrarı boş bırakılamaz.").Matches(x=>x.Password).WithMessage("Şifreler birbiri ile uyumlu değil");

        }
    }
}
