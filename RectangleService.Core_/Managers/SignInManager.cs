using RectangleService.Interfaces;
using RectangleService.Models.RequestModels;

namespace RectangleService.BL.Managers
{
    public class SignInManager : ISignInManager
    {
        public async Task<bool> CheckIfUserExistsAsync(string username)
        {
            //TODO implement
            return true;
        }

        public async Task<bool> PasswordSignInAsync(LoginModel model)
        {
            //TODO implement
            return true;
        }
    }
}
