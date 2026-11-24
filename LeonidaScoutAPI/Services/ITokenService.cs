using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.Services;

public interface ITokenService
{
    AuthResponseDto CreateToken(User user);
}
