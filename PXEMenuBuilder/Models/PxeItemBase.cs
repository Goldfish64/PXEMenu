//
//  PxeItemBase.cs
//
//  Copyright © 2025 John Davis. All rights reserved.
//

using System.Text.Json.Serialization;

namespace PXEMenuBuilder.Models {
  /// <summary>
  /// Represents the base class for PXE items.
  /// </summary>
  [JsonDerivedType(typeof(PxeBootEntry), typeDiscriminator: "BootEntry")]
  [JsonDerivedType(typeof(PxeMenu), typeDiscriminator: "Menu")]
  public abstract class PxeItemBase {
    /// <summary>
    /// Gets or sets the name of the item.
    /// </summary>
    public string Name { get; set; } = "Unnamed";

    /// <summary>
    /// Gets or sets the menu offset. This property is not used in the config file.
    /// </summary>
    [JsonIgnore]
    public int MenuOffset { get; set; } = 0;

    /// <summary>
    /// Gets or sets the list of platforms the item should appear on.
    /// If not present, item will appear on all platforms.
    /// </summary>
    public List<PxePlatformKind>? Platforms { get; set; }
  }
}
