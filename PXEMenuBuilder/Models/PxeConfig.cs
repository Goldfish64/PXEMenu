//
//  PxeConfig.cs
//
//  Copyright © 2025 John Davis. All rights reserved.
//

namespace PXEMenuBuilder.Models {
  /// <summary>
  /// Represents a PXE configuration.
  /// </summary>
  public class PxeConfig : PxeMenu {
    /// <summary>
    /// Gets or sets the PXE boot entry templates.
    /// </summary>
    public Dictionary<string, PxeTemplate> Templates { get; set; } = [];
  }
}
