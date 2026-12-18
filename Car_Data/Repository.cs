using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Car_Infrastructure
{
    // تطبيق نمط المستودع (Repository Pattern) للتعامل مع الـ EF Core Context بشكل معزول ومنظم
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly CarRentalDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(CarRentalDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();//context.vehicle
        }

        public IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query.ToList();
        }

        public T? GetById(int id)
        {
            return _dbSet.Find(id);
        }
      
        public void Add(T entity)
        {
            _dbSet.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            Save();
        }
        
        public bool Patch(int id, JsonPatchDocument<T> patchDocument)
        {
            var entity = _dbSet.Find(id);

            if (entity == null)
            {
                return false;
            }

            patchDocument.ApplyTo(entity);

            Save();

            return true;
        }

        // تابع حذف سجل بواسطة المعرف ID
        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                Save();
            }
        }
        // تنفيذ البحث بشرط محدد (Where) داخل SQL Server مع إمكانية عمل Join (Include) للجداول المرتبطة
        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            // نبدأ بـ IQueryable ليبقى الاستعلام قيد البناء لقاعدة البيانات
            IQueryable<T> query = _dbSet;

            // إضافة الجداول الفرعية المطلوبة (JOIN)
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            // تطبيق شرط الفلترة (WHERE) ثم تنفيذ الاستعلام وإرجاع النتيجة
            return query.Where(predicate).ToList();
        }

        // حفظ التغييرات في قاعدة البيانات
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
