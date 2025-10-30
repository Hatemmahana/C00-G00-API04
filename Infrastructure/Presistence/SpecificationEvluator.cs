using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence
{
    internal static class SpecificationEvluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> inputQuery,
            ISpecification<TEntity, Tkey> specification) where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery;

            #region WHERE
            if (specification.Criteria is not null)
            {
                query = query.Where(specification.Criteria);

            } 
            #endregion

            #region Order
            if (specification.OrderBy is not null)
                query = query.OrderBy(specification.OrderBy);

            if (specification.OrderByDescending is not null)
                query = query.OrderByDescending(specification.OrderByDescending);

            #endregion

            #region INCLUDE
            if (specification.IncludeExpressions is not null && specification.IncludeExpressions.Count() > 0)
            {
                //foreach (var expression in specification.IncludeExpressions) 
                //{
                //    query = query.Include(expression); 
                //}

                query = specification.IncludeExpressions.Aggregate(query, (currentQuery, expression) => currentQuery.Include(expression));
            }
            #endregion

            if (specification.IsPaginated)
                query = query.Skip(specification.Skip).Take(specification.Take);

            return query;
        }
    }
}
