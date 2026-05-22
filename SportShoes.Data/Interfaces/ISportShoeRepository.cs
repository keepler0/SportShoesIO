using SportShoes.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoes.Data.Interfaces
{
    public interface ISportShoeRepository
    {
        List<SportShoe> GetAll();
        SportShoe? GetById(int id);
        IQueryable<SportShoe> Query();
        void Add(SportShoe sportShoe);
        void Update(SportShoe sportShoe);
        void Delete(int id);
        bool Exist(string model,int brandId,int sportId,int sizeId, int? id = null);
    }
}
