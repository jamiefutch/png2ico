using BasicUtils;
using png2icoUtils;
using BasicUtils.ConsoleUtils;
// See https://aka.ms/new-console-template for more information


var inputFileName = args.Length > 0 ? args[0] : "";
var outputFileName = args.Length > 1 ? args[1] : "";

if (string.IsNullOrEmpty(inputFileName) || string.IsNullOrEmpty(outputFileName))
{
    $"Usage: {AppDomain.CurrentDomain.FriendlyName} <input.png> <output.ico>".pl();
    return;
}

if (File.Exists(outputFileName))
{
    File.Delete(outputFileName);
    return;
}

using PngConverter pngConverter = new PngConverter() ;
pngConverter.ConvertPngToIco2(inputFileName, outputFileName);
$"Converted: {inputFileName} to {outputFileName}".pl();
return;

