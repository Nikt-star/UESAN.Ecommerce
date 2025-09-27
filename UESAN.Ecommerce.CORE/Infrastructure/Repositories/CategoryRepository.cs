using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UESAN.Ecommerce.CORE.Core.Entities;
using UESAN.Ecommerce.CORE.Core.Interfaces;
using UESAN.Ecommerce.CORE.Infractructure.Data;

namespace UESAN.Ecommerce.CORE.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly StoreDbContext _Context;
        public CategoryRepository(StoreDbContext context)
        {
            _Context = context;
        }
        //
        public IEnumerable<Category> GetCategories()
        {
            //var context = new StoreDbContext();
            //var categories = context.Category.ToList();
            //return categories;
            return _Context.Category.ToList();

        }
        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _Context.Category.ToListAsync();
        }
        public async Task<Category?> GetCategoryById(int id)
        {
            return await _Context
                .Category
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }
        //public async Task<bool> InsertCategory(Category category)
        //{
        //    await _Context.Category.AddAsync(category);
        //    int rows = await _Context.SaveChangesAsync();
        //    return rows > 0;
        //}
        public async Task<int> InsertCategory(Category category)
        {
            await _Context.Category.AddAsync(category);
            await _Context.SaveChangesAsync();
            return category.Id;
        }
        public async Task DeleteCategory(int id)
        {
            var category = await _Context.Category.FindAsync(id);
            if (category != null)
            {

                _Context.Category.Remove(category);
                await _Context.SaveChangesAsync();
            }
        }
        public async Task DeleteCategoryLogin(int id)
        {
            var category = await _Context.Category.FindAsync(id);
            if (category != null)
            {
                category.IsActive = false;
                _Context.Category.Update(category);
                await _Context.SaveChangesAsync();
            }
        }
        public async Task UpdateCategory(Category category)
        {

            _Context.Category.Update(category);
            await _Context.SaveChangesAsync();
        }
    }
}
