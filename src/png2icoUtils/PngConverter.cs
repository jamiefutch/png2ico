using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Mime;

namespace png2icoUtils;

public record ImageProperties
{
    public int OutputHeight { get; set; }
    public int OutputWidth { get; set; }

}

/// <summary>
/// Provides functionality to convert PNG images to ICO format.
/// </summary>
public class PngConverter : IDisposable
{

    /// <summary>
    /// Converts a PNG image file to an ICO file with the specified output dimensions.
    /// </summary>
    /// <param name="inputFilename">The full path to the source PNG file.</param>
    /// <param name="outputFileName">The full path where the resulting ICO file will be saved.</param>
    /// <param name="height">The height of the output icon in pixels. Defaults to 32.</param>
    /// <param name="width">The width of the output icon in pixels. Defaults to 32.</param>
    /// <exception cref="ArgumentException">
    /// Thrown if <paramref name="inputFilename"/> or <paramref name="outputFileName"/> is null or empty,
    /// or if the input file does not exist.
    /// </exception>
    public void ConvertPngToIco2(string inputFilename,
        string outputFileName,
        int height = 32,
        int width = 32)
    {
    #pragma warning disable CA1416

        if (string.IsNullOrEmpty(inputFilename) || string.IsNullOrEmpty(outputFileName))
        {
            throw new ArgumentException("Input and output file names cannot be null or empty.");
        }

        if (!File.Exists(inputFilename))
        {
            throw new ArgumentException("Input doesn't exist");
        }
                               
        Bitmap origBigBitmap = (Bitmap)Image.FromFile(inputFilename);
        Bitmap resizedBitmap = new Bitmap(origBigBitmap, width, height);

        if (File.Exists(outputFileName))
        {
            File.Delete(outputFileName);    
        }

        using (FileStream stream = File.OpenWrite(outputFileName))
        {
            //Bitmap bitmap = (Bitmap)Image.FromFile(inputFilename);
            Icon.FromHandle(resizedBitmap.GetHicon()).Save(stream);
            stream.Flush();
        }
    #pragma warning restore CA1416
    }
    
    public void ConvertPngToIco2ForWinforms(string inputFilename,
        string outputFileName)
    {
    #pragma warning disable CA1416

        if (string.IsNullOrEmpty(inputFilename) || string.IsNullOrEmpty(outputFileName))
        {
            throw new ArgumentException("Input and output file names cannot be null or empty.");
        }

        if (!File.Exists(inputFilename))
        {
            throw new ArgumentException("Input doesn't exist");
        }
        
        //Bitmap origBigBitmap = (Bitmap)Image.FromFile(inputFilename);
        //Bitmap resizedBitmap = new Bitmap(origBigBitmap, width, height);

        if (File.Exists(outputFileName))
        {
            File.Delete(outputFileName);    
        }

        // using (FileStream stream = File.OpenWrite(outputFileName))
        // {
        //     //Bitmap bitmap = (Bitmap)Image.FromFile(inputFilename);
        //     Icon.FromHandle(resizedBitmap.GetHicon()).Save(stream);
        //     stream.Flush();
        // }
    #pragma warning restore CA1416
    }

    private Bitmap ResizeBitmap(string bitmapFilePath, int width, int height)
    {
        Bitmap origBigBitmap = (Bitmap)Image.FromFile(bitmapFilePath);
        Bitmap resizedBitmap = new Bitmap(origBigBitmap, width, height);
        return resizedBitmap;
    }
    
    

    /// <summary>
    /// Appends the icon output size to the filename
    /// </summary>
    /// <param name="filename"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>
    private string AppendSizeToFileName(string filename, int width, int height)
    {
        var arrFilename = filename.Split('.');
        if (arrFilename.Length < 2)
        {
            return filename;
        }
        return $"{arrFilename[0]}-{width}x{height}.{arrFilename[1]}";
    }

    public void Dispose()
    {
        // No unmanaged resources to release in this class.
        // If additional resources are added in the future, implement proper disposal logic here.
        GC.SuppressFinalize(this);
    }
}

