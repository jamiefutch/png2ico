# png2ico

A simple .NET 8 utility for converting PNG images to Windows ICO files.

## Features

- Converts PNG files to ICO format.
- Allows specifying output icon dimensions (width and height).
- Handles invalid input and file overwrites gracefully.
- Written in C# 12, targeting .NET 8.

## Usage

### Command Line

You can use the provided application from the command line:

```dotnet run --project src/png2icoApp <input.png> <output.ico

- `<input.png>`: Path to the source PNG file.
- `<output.ico>`: Path where the ICO file will be saved.
```

### In Code

You can use the `PngConverter` class in your own .NET projects:

```
using png2icoUtils;
var converter = new PngConverter(); 
converter.ConvertPngToIco2("input.png", "output.ico", height: 32, width: 32);
```

## API

### `PngConverter.ConvertPngToIco2`

```
/// <summary> /// Converts a PNG image file to an ICO file with the specified output dimensions. /// </summary> /// 
```

### License

```
The MIT License (MIT)
Copyright © 2025 Jamie Futch

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the “Software”), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED “AS IS”, WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```




