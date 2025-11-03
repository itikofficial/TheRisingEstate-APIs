using TheRisingEstate.Data;
using TheRisingEstate.Repository_Pattern.Interface;

namespace TheRisingEstate.Repository_Pattern.Repositories
{
    public class Property_typeRepo : IProperty_types
    {

        private readonly ApplicationDbContext _context;

        public Property_typeRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public ApiResponse GetPropertyTypes()
        {
			try
			{
                var propertyTypes = _context.Property_Types.ToList();
                return new ApiResponse { Success=true ,Result=propertyTypes };
			}
			catch (Exception ex)
			{

				throw ex;
			}
        }
    }
}
