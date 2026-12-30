//
//  PxePlatformKind.cs
//
//  Copyright © 2025-2027 John Davis. All rights reserved.
//

using System.Text.Json.Serialization;

namespace PXEMenuBuilder.Models;

  /// <summary>
  /// Specifies the platform the PXE item should appear on.
  /// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<PxePlatformKind>))]
  public enum PxePlatformKind {
    /// <summary>
    /// Indicates the legacy BIOS platform (32-bit and 64-bit).
    /// </summary>
    BIOS,

    /// <summary>
    /// Indicates the 32-bit EFI platform.
    /// </summary>
    EFI32,

    /// <summary>
    /// Indicates the 64-bit EFI platform.
    /// </summary>
    EFI64
  }
