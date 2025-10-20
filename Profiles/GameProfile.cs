using AutoMapper;
using FluentValidation;

public class GameProfile: Profile
{
    public GameProfile()
    {
        CreateMap<Game, GameReadDto>();
        CreateMap<GameCreateDto, Game>();
    }
}



public class GameCreateDtoValidator : AbstractValidator<GameCreateDto>
{
    public GameCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
