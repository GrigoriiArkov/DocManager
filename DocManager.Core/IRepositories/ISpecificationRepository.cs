using DocManager.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocManager.Core.IRepositories
{
    public interface ISpecificationRepository
    {
        public int Add(SpecificationDto  specification);

        public List<SpecificationDto> GetAll();

        public SpecificationDto GetById(int id);

        public void DeleteById(int id);

        public void Update(SpecificationDto specification);
    }
}
