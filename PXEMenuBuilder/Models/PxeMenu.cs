//
//  PxeMenu.cs
//
//  Copyright © 2025 John Davis. All rights reserved.
//

namespace PXEMenuBuilder.Models {
  /// <summary>
  /// Represents a PXE menu.
  /// </summary>
  public class PxeMenu : PxeItemBase {
    /// <summary>
    /// Gets or sets the PXE items in the menu.
    /// </summary>
    public List<PxeItemBase> Items { get; set; } = [];
  }
}
