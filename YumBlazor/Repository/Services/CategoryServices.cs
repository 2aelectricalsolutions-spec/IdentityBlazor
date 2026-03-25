using YumBlazor.Data;
using Microsoft.EntityFrameworkCore;
using YumBlazor.Data.Models;
using YumBlazor.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
namespace YumBlazor.Repository.Services
{
    public class CategoryServices : ICategoryServices
    {
        private readonly ApplicationDbContext _context;

        public CategoryServices(ApplicationDbContext context)

        {
            _context = context;
        }
        //HttpGet 
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _context.Categories.ToListAsync();

        }
        //HttpGet by id 
        public async Task<Category> GetCategoryById(int categoryId)
        {
            //if (categoryId <= 0)
            //{
            //    throw new ArgumentException("Invalid category ID.");
            //}
            //if (!await _context.Categories.AnyAsync(c => c.CategoryId == categoryId))
            //{
            //    throw new KeyNotFoundException($"Category with ID {categoryId} not found.");
            //}
            //var category = await _context.Categories.FindAsync(categoryId);
            //if (category == null)
            //{
            //    { throw new KeyNotFoundException($"Category with ID {categoryId} not found."); }
            //    //return await _context.Categories.FindAsync(categoryId);
            //}
            var categoryByID = await _context.Categories.FindAsync(categoryId);
            if (categoryByID == null)
            {
                throw new KeyNotFoundException($"Category with ID {categoryId} not found.");
            }   
            return categoryByID;
            
        }
        //HttpPost
        [HttpPost]
        public async Task AddCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Category cannot be null.");
            }

            var existeCategoria = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == category.Name);

            if (existeCategoria is null)
            {
                await _context.Categories.AddAsync(category);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"A category with the name '{category.Name}' already exists.");
            }
            
           
        }
        //HttpPut
        [HttpPost]
        public async Task UpdateCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Category cannot be null.");
            }
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == category.CategoryId))
            {
                throw new KeyNotFoundException($"Category with ID {category.CategoryId} not found.");
            }
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
        //httpGet Delete
        [HttpGet]
        public async Task<Category> DeleteCatgegoryById(int categoryId)
        {
            
            var categoryByID = await _context.Categories.FindAsync(categoryId);
            if (categoryByID == null)
            {
                throw new KeyNotFoundException($"Category with ID {categoryId} not found.");
            }
            return categoryByID;

        }

        //HttpDelete
        [HttpPost] 
        public async Task DeleteCategory(int categoryID)
        {
            //if (categoryID == null)
            //{
            //    throw new ArgumentNullException(nameof(category), "Category cannot be null.");
            //}
            //if (!await _context.Categories.AnyAsync(c => c.CategoryId == category.CategoryId))
            //{
            //    throw new KeyNotFoundException($"Category with ID {category.CategoryId} not found.");
            //}
            var categoryToDelete= await _context.Categories.FindAsync(categoryID);
            if (categoryToDelete == null)
            {
                throw new KeyNotFoundException($"Category with ID {categoryID} not found.");
            }
            _context.Categories.Remove(categoryToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
