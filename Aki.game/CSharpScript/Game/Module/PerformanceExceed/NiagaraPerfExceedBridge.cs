using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.PerformanceExceed;

internal static class NiagaraPerfExceedBridge
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string? CaptureNative(nint world);

	public static PerfExceedSample? Capture()
	{
		UWorld world = GlobalData.World;
		if (world == null)
		{
			return null;
		}
		string text = CaptureNative(((UnrealObject)world).NativePtr);
		GC.KeepAlive(world);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Json.Parse<PerfExceedSample>(text, (JsonSerializerOptions)null) ?? throw new InvalidOperationException("PerfExceed plugin snapshot deserialization failed");
	}
}
