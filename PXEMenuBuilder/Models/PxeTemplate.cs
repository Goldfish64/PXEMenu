//
//  PxeBootEntry.cs
//
//  Copyright © 2025 John Davis. All rights reserved.
//

namespace PXEMenuBuilder.Models {
  /// <summary>
  /// Represents a PXE bootable item.
  /// </summary>
  public class PxeTemplate {
    /// <summary>
    /// Gets or sets the list of commands to execute when booting the template.
    /// </summary>
    public List<string> Commands { get; set; } = [];
  }
}
