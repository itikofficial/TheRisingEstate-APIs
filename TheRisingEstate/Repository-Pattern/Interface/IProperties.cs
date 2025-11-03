using Microsoft.AspNetCore.Mvc;
using TheRisingEstate.Data.BOS;

namespace TheRisingEstate.Repository_Pattern.Interface
{
    public interface IProperties
    {
        ApiResponse getProperties();
        ApiResponse getPropertiesbyID(int id);
        ApiResponse manageProperties( PropertiesBO obj);
        ApiResponse uploadFiles(List<IFormFile> files, int propertyID);
        ApiResponse DeleteProperty(int id);


    }
}
