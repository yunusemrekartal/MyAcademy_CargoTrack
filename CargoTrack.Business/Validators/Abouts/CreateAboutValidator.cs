using CargoTrack.DTO.DTOs.AboutDTOs;
using FluentValidation;

namespace CargoTrack.Business.Validators.Abouts
{
    public class CreateAboutValidator :AbstractValidator<CreateAboutDto>
    {
        public CreateAboutValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık Boş Bırakılamaz");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama Boş Bırakılamaz");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Görsel Url Boş Bırakılamaz");
        }
    }
}
