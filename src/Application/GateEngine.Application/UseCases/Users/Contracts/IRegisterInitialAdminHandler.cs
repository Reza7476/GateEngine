using GateEngine.Application.UseCases.Contracts.Dtos;
using GateEngine.Share.Interfaces;

namespace GateEngine.Application.UseCases.Users.Contracts;
public interface IRegisterInitialAdminHandler : IScope
{
    Task HandlerAsync(AddInitialAdminHandlerDto dto);
}
