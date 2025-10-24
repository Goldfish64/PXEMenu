//
//  PxeBootEntry.cs
//
//  Copyright © 2025 John Davis. All rights reserved.
//

namespace PXEMenuBuilder.Models {
  /// <summary>
  /// Represents a PXE bootable item.
  /// </summary>
  public class PxeBootEntry : PxeItemBase {
    /// <summary>
    /// Gets or sets the list of commands to execute when booting the entry.
    /// </summary>
    public List<string>? Commands { get; set; }

    /// <summary>
    /// Gets or sets the name of the template.
    /// </summary>
    public string? Template { get; set; }

    /// <summary>
    /// Gets or sets the template parameter.
    /// </summary>
    public string? TemplateParam { get; set; }
  }
}
