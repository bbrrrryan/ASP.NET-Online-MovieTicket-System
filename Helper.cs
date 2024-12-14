using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace Demo;

public class Helper
{
    private readonly IWebHostEnvironment en;

    public Helper(IWebHostEnvironment en)
    {
        this.en = en;
    }

    // ------------------------------------------------------------------------
    // Photo Upload
    // ------------------------------------------------------------------------

    public string ValidatePhoto(IFormFile f)
    {
        var reType = new Regex(@"^image\/(jpeg|png)$", RegexOptions.IgnoreCase);
        var reName = new Regex(@"^.+\.(jpeg|jpg|png)$", RegexOptions.IgnoreCase);

        if (!reType.IsMatch(f.ContentType) || !reName.IsMatch(f.FileName))
        {
            return "Only JPG and PNG photo is allowed.";
        }
        else if (f.Length > 1 * 1024 * 1024)
        {
            return "Photo size cannot more than 1MB.";
        }

        return "";
    }

    public string SavePhoto(IFormFile f, string folder)
    {
        // TODO
        var file = Guid.NewGuid().ToString("n") + ".jpg"; //Genrate unique file name
        var path = Path.Combine(en.WebRootPath, folder, file); //get the full local file path

        var options = new ResizeOptions
        {
            Size = new(200, 200),
            Mode = ResizeMode.Crop, //setting size by using crop
        };

        //Install the extension library that to crop and resize the photo
        using var stream = f.OpenReadStream(); //Load the image from  the uploaded file
        using var img = SixLabors.ImageSharp.Image.Load(stream);
        img.Mutate(x => x.Resize(options)); //Resize and save
        img.Save(path);

        return file;
    }

    public void DeletePhoto(string file, string folder)
    {
        // TODO
        file = Path.GetFileName(file);
        var path = Path.Combine(en.WebRootPath, folder, file);
        File.Delete(path);
    }
}
