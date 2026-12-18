using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Car_Infrastructure
{
    // واجهة عامة (Generic Interface) تحدد توابع القراءة والكتابة والتعديل والحذف القياسية
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes);
        // تابع جديد للبحث المفلتر داخل قاعدة البيانات مباشرة مع دعم تضمين الجداول المرتبطة
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        bool Patch(int id, JsonPatchDocument<T> patchDocument);
        void Save();
    }
}
