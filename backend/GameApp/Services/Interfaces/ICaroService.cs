using GameApp.Core.Dtos;

namespace GameApp.Services.Interfaces
{
    public interface ICaroService
    {
        CaroGameDto StartNewGame(string difficulty);
        CaroGameDto MakeMove(CaroMoveDto move);
    }
}