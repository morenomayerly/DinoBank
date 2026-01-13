using DinoBank.Domain.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinoBank.Persistence.Database
{
    public interface IDataBaseService
    {
        List<UserEntity> GetAll();
        bool create(UserEntity User);
        bool Update(UserEntity User);
        bool Dalate(int id);


    }
}
