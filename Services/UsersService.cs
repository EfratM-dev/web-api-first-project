using Entities;
using Repository;

namespace Services
{
    public class UsersService : IUsersService
    {
        private IUsersRepository usersRepository;

        public UsersService(IUsersRepository usersRepository)
        {
            this.usersRepository = usersRepository;
        }

        public async  Task<User> GetById(int id)
        {
            return await usersRepository.GetById(id);
        }
        
        public async Task<User> Post(User user)
        {
            bool emailExist = await usersRepository.IsEmailExist(user.Email);
            if(emailExist)
            {
                throw new Exception("Email already exist");
            }
            return await usersRepository.Post(user);
        }
        public async Task<User> Login(LoginUser loginUser)
        {
            return await usersRepository.Login(loginUser);
        }
        public async Task Put(int id, User userToUpdate)
        {
            bool emailExist = await usersRepository.IsEmailExist(userToUpdate.Email, id);
            if(emailExist)
            {
                throw new Exception("Email already exist");
            }
            await usersRepository.Put(id, userToUpdate);
        }
    }
}
