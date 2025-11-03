using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using TheRisingEstate.Data;
using TheRisingEstate.Data.BOS;
using TheRisingEstate.Data.Models;
using TheRisingEstate.Repository_Pattern.Interface;

namespace TheRisingEstate.Repository_Pattern.Repositories
{
    public class PropertiesRepo : IProperties

    {
        public static IWebHostEnvironment _environment;
       
        private readonly ApplicationDbContext _context;

        public PropertiesRepo(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        public ApiResponse getProperties()
        {
            try
            {
                //var properties = _context.Properties.ToList();
                var properties = (from a in _context.Properties
                                  join b in _context.Property_Types on a.PropertyType equals b.Id
                                  //join c in _context.Property_Images on a.Id equals c.PropertyId
                                  select new
                                  {
                                      Id = a.Id,
                                      area = a.Area,
                                      title = a.Title,
                                      description = a.Description,
                                      isFurnished = a.IsFurnished,
                                      PropertyType = b.Name,
                                      balconies = a.Balconies,
                                      facing = a.Facing,
                                      location = a.Location,
                                      BHK=a.BHK,
                                      images = _context.Property_Images.Where(x=>x.PropertyId==a.Id).ToList(),
                                  }).OrderByDescending(x=>x.Id).ToList();

                if (properties.Count > 0 )
                {
                    return new ApiResponse { Success = true, Result = properties };
                }
                else
                {
                    return new ApiResponse { Success = false, Message="No Data Found" };

                }


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public ApiResponse getPropertiesbyID(int id)
        {
            try
            {
                //var properties = _context.Properties.ToList();
                var properties = (from a in _context.Properties.Where(x=>x.Id==id)
                                  join b in _context.Property_Types on a.PropertyType equals b.Id
                                  //join c in _context.Property_Images on a.Id equals c.PropertyId
                                  select new
                                  {
                                      Id = a.Id,
                                      area = a.Area,
                                      title = a.Title,
                                      description = a.Description,
                                      isFurnished = a.IsFurnished,
                                      PropertyType = b.Name,
                                      balconies = a.Balconies,
                                      facing = a.Facing,
                                      location = a.Location,
                                      BHK = a.BHK,
                                      images = _context.Property_Images.Where(x => x.PropertyId == a.Id).ToList(),
                                  }).FirstOrDefault();

                if (properties!=null)
                {
                    return new ApiResponse { Success = true, Result = properties };
                }
                else
                {
                    return new ApiResponse { Success = false, Message = "No Data Found" };

                }


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ApiResponse manageProperties( PropertiesBO obj)
        {
            try
            {
                if (obj.Id == 0)
                {
                    //add
                    Properties properties = new Properties()
                    {
                        Description = obj.Description??"",
                        Balconies = obj.Balconies ?? 0,
                        BHK = obj.BHK ?? 0,
                        Facing = obj.Facing ?? "",
                        IsFurnished = obj.IsFurnished ?? false,
                        Location = obj.Location,
                        PropertyType = obj.PropertyType ?? 0,
                        Title = obj.Title,
                        Area=obj.Area,
                    };
                   _context.Properties.Add(properties);
                    _context.SaveChanges();

                    //if (obj.images.Count > 0)
                    //{
                    //    foreach (var file in obj.images)
                    //    {
                    //        if (file.Length > 0)
                    //        {
                    //            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads","Images");

                    //            // Create the directory if it doesn't exist
                    //            if (!Directory.Exists(uploadsFolder))
                    //            {
                    //                Directory.CreateDirectory(uploadsFolder);
                    //            }
                    //            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                    //            // Construct the file path
                    //            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    //                    // Save the file to the server
                    //                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    //                    {
                    //                         file.CopyTo(fileStream);
                    //                    }
                    //                }
                    //            }
                            
                    //    }
                return new ApiResponse { Result = properties.Id, Success = true };


                }
                else
                {
                  //update
                  var propData=_context.Properties.Where(x=>x.Id==obj.Id).FirstOrDefault();
                    if (propData != null)
                    {
                        Properties properties = new Properties()
                        {
                            Id=obj.Id,

                            Description = obj.Description ?? "",
                            Balconies = obj.Balconies ?? 0,
                            BHK = obj.BHK ?? 0,
                            Facing = obj.Facing ?? "",
                            IsFurnished = obj.IsFurnished ?? false,
                            Location = obj.Location,
                            PropertyType = obj.PropertyType ?? 0,
                            Title = obj.Title,
                            Area = obj.Area,

                        };
                        _context.Properties.Update(properties);
                        _context.SaveChanges();


                    }
                    else
                    {
                        return new ApiResponse { Message="No Data Found To Update", Success = false };

                    }

                }
                return new ApiResponse { Result = "ok", Success = true };
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ApiResponse uploadFiles(List<IFormFile> files, int propertyID)
        {
            try
            {
                if (files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "Images");

                            // Create the directory if it doesn't exist
                            if (!Directory.Exists(uploadsFolder))
                            {
                                Directory.CreateDirectory(uploadsFolder);
                            }
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                            // Construct the file path
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            // Save the file to the server
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(fileStream);
                            }
                            StoreImageData(uniqueFileName, propertyID);

                        }

                    }

                }
                return new ApiResponse { Result = "" };
            }
            catch (Exception)
            {

                throw;
            }
        }



        private void StoreImageData(string guid,int propertyid)
        {
            Property_images property_Images = new Property_images()
            {
                Image = guid,
                PropertyId = propertyid
            };
            _context.Property_Images.Add(property_Images);
            _context.SaveChanges();
        }

        public ApiResponse DeleteProperty(int id)
        {
            try
            {  
                var propertyimages= _context.Property_Images.Where(x=>x.PropertyId==id).ToList();
                if (propertyimages.Count>0)
                {
                    foreach (var item in propertyimages)
                    {
                        var filepath = Path.Combine(_environment.WebRootPath, "uploads", "Images",item.Image);
                        if (File.Exists(filepath))
                        {
                            // If file found, delete it
                            File.Delete(filepath);

                            _context.Property_Images.Remove(item);
                            _context.SaveChanges();

                        }
                        else
                        {

                        };

                    }
                }
                var propertyData = _context.Properties.Where(x => x.Id == id).FirstOrDefault();

                if (propertyData != null)
                {
                    _context.Properties.Remove(propertyData);
                    _context.SaveChanges();
                    return new ApiResponse { Success=true, Message = "Deleted" };

                }
                else
                {
                    return new ApiResponse { Success=false, Message = "No data found" };
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

  
}
