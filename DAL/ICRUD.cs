using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public  interface  ICRUD <T>
    {
        List<T> GetAll();
        T GetById(int id);
        bool AddNew(T entity);  
        bool Update(T newEntity);
        bool Delete(int id);


    }
}
