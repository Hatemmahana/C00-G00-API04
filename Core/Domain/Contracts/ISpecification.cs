using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface ISpecification<TEntity,Tkey> where TEntity : BaseEntity<Tkey>

    {
        // Segniture For Where Expression
       public Expression<Func<TEntity, bool>>? Criteria { get; }

        // Segniture For Include Expression
        public List< Expression<Func<TEntity,object>>> IncludeExpressions { get; }

        // Segniture For Include OrderBy
        
        public Expression<Func<TEntity,object>> OrderBy { get; }
        public Expression<Func<TEntity, object>> OrderByDescending { get; }

        // Segneture For Pagenation [ int ]
        public int Skip { get; }
        public int Take { get; }
        public bool IsPaginated { get; }

        


    }
}
