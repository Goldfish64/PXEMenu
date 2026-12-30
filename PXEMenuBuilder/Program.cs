//
//  Program.cs
//
//  Copyright © 2025-2027 John Davis. All rights reserved.
//

using System.Text.Json;
using System.Text.Json.Serialization;
using PXEMenuBuilder.Models;

namespace PXEMenuBuilder;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(PxeConfig))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
internal partial class PxeSourceGenerationContext : JsonSerializerContext { }

public class Program {
  private static void BuildPxeSubMenu(StringWriter stringWriter, PxeConfig pxeConfig, PxeMenu pxeMenu, PxeMenu? parentMenu,
    PxePlatformKind platform, ref int menuOffset) {
    var menuOffsetItem = menuOffset;
    var shortcutKey = 'a';

    //
    // Build menu listing.
    //
    Console.WriteLine($"START Menu: {pxeMenu.Name}, parent: {parentMenu?.Name ?? "none"}");
    foreach (var item in pxeMenu.Items) {
      // Skip non-applicable platforms.
      if (item.Platforms?.Contains(platform) == false) {
        continue;
      }

      item.MenuOffset = menuOffset;
      stringWriter.Write($"item --key {shortcutKey} item_{item.MenuOffset} {shortcutKey.ToString().ToUpper()}. {item.Name}");

      menuOffset++;
      shortcutKey++;

      if (item is PxeMenu) {
        stringWriter.WriteLine("  -->");
      } else {
        stringWriter.WriteLine();
      }
    }

    //
    // Build menu commands.
    //
    if (parentMenu != null) {
      stringWriter.WriteLine($"choose selected || goto item_{parentMenu.MenuOffset}");
    } else {
      stringWriter.WriteLine("choose selected");
    }
    stringWriter.WriteLine("goto ${selected}");

    //
    // Build item definitions.
    //
    foreach (var item in pxeMenu.Items) {
      // Skip non-applicable platforms.
      if (item.Platforms?.Contains(platform) == false) {
        continue;
      }

      stringWriter.WriteLine();
      stringWriter.WriteLine($":item_{menuOffsetItem}");
      menuOffsetItem++;

      if (item is PxeMenu pxeSubMenu) {
        stringWriter.WriteLine($"menu {item.Name}");
        BuildPxeSubMenu(stringWriter, pxeConfig, pxeSubMenu, pxeMenu, platform, ref menuOffset);
      } else if (item is PxeBootEntry pxeBootEntry) {
        Console.WriteLine($"  Boot entry {pxeBootEntry.Name}");

        // Write template if present.
        if (!string.IsNullOrEmpty(pxeBootEntry.Template)) {
          if (pxeConfig.Templates.TryGetValue(pxeBootEntry.Template, out PxeTemplate? pxeTemplate) && pxeTemplate != null) {
            var templateString = string.Join('\n', pxeTemplate.Commands.Select(s => s.Trim()));
            stringWriter.WriteLine(templateString.Replace("$$PARAM$$", pxeBootEntry.TemplateParam));
          }
        }

        // Write commands.
        if (pxeBootEntry.Commands != null) {
          stringWriter.WriteLine(string.Join('\n', pxeBootEntry.Commands.Select(s => s.Trim())));
        }
      }
    }

    Console.WriteLine($"END Menu: {pxeMenu.Name}, parent: {parentMenu?.Name ?? "none"}");
  }

  private static void BuildPxeMenu(PxeConfig pxeConfig, PxePlatformKind platform, string filePath) {
    var menuOffset = 0;

    //
    // Build the iPXE menu file.
    //
    using var stringWriter = new StringWriter();
    stringWriter.WriteLine("#!ipxe");

    stringWriter.WriteLine($":item_{menuOffset}");
    stringWriter.WriteLine($"menu {pxeConfig?.Name.Replace("$$PLATFORM$$", platform.ToString())}");
    menuOffset++;

    BuildPxeSubMenu(stringWriter, pxeConfig!, pxeConfig!, null, platform, ref menuOffset);

    Console.WriteLine($"Got menu {pxeConfig?.Name}");

    File.WriteAllText(filePath, stringWriter.ToString());
  }

  static void Main(string[] args) {
    //
    // Deserialize the JSON file.
    //
    PxeConfig? pxeConfig = null;
    try {
      var jsonContents = File.ReadAllText(@"pxemenu.json");
      pxeConfig = JsonSerializer.Deserialize(jsonContents, typeof(PxeConfig), PxeSourceGenerationContext.Default) as PxeConfig;
    } catch { }

    if (pxeConfig == null) {
      Console.WriteLine("Failed to read JSON PXE menu file. Please ensure pxemenu.json exists and is valid.");
      return;
    }

    //
    // Build the menus.
    //
    BuildPxeMenu(pxeConfig, PxePlatformKind.BIOS, @"pxemenu_bios.cfg");
    BuildPxeMenu(pxeConfig, PxePlatformKind.EFI32, @"pxemenu_efi32.cfg");
    BuildPxeMenu(pxeConfig, PxePlatformKind.EFI64, @"pxemenu_efi64.cfg");
  }
}
