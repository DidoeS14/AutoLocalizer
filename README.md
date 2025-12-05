# AutoLocalizer

[![License: Unlicense](https://img.shields.io/badge/License-Unlicense-blue.svg)](https://unlicense.org/)
[![Platform](https://img.shields.io/badge/Platform-Windows-blue)](https://github.com/)

**AutoLocalizer** is a lightweight tool for automating the localization of .NET projects. It supports **WinForms** and **WPF** by extracting UI text elements and generating language-specific `.resx` files. Originally created for personal use, it’s designed to simplify multilingual application development and is easily extensible for future improvements.

---

## Features

- Scan WinForms `.cs` and WPF `.xaml` files for controls and text content.
- Generate `.resx` resource files for multiple languages.
- Default language file (`en-US-default`) includes actual values, while other language files contain only keys for translation.
- Simple UI for selecting project folder and managing language tags.
- Designed to be extensible for future enhancements.

---
## Example

If your project has two tags: `en-EN, bg-BG`, the tool will generate:

- `language-en-EN-default.resx` → contains keys and values  
- `language-bg-BG.resx` → contains keys only  

---

## Usage / Future Plans

1. Run the application.
2. Select your project folder using the **Browse** button.
3. Choose your project type (**WinForms** or **WPF**).
4. Add language tags in the text field or use the dropdown.
5. Click **Generate** to create `.resx` files in the project folder.

---

## License

This project is released into the public domain under [The Unlicense](https://unlicense.org/). You can freely use, modify, and distribute it without restrictions.

---

## Contributing

Contributions are welcome! Feel free to open issues or submit pull requests to improve functionality, fix bugs, or enhance the UI.

## TODO / Planned Features

- [ ] Add proper error handling for invalid projects or missing files.  
- [ ] Test and improve **WinForms** project option.  
- [ ] Add more configuration options for generating `.resx` files.  
- [ ] Improve the application visuals for a more modern and professional look.  
- [ ] Increase flexibility by supporting additional project structures and options.  
- [ ] Explore using the Google Translation API to automate translations further.  


