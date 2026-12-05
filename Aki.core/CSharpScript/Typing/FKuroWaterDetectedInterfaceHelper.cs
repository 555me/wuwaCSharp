using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FKuroWaterDetectedInterfaceHelper
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Execute_BroadcastWaterDetectedTick_Internal(nint obj, float deltaTime, float waterSurface, FVector location);

	public static void Execute_BroadcastWaterDetectedTick(UObject? obj, float deltaTime, float waterSurface, FVector location)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedTick] UObject为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Execute_BroadcastWaterDetectedTick_Internal(((UnrealObject)obj).NativePtr, deltaTime, waterSurface, location);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Execute_BroadcastWaterDetectedStart_Internal(nint obj);

	public static void Execute_BroadcastWaterDetectedStart(UObject? obj)
	{
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedStart] UObject为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Execute_BroadcastWaterDetectedStart_Internal(((UnrealObject)obj).NativePtr);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Execute_BroadcastWaterDetectedEnd_Internal(nint obj);

	public static void Execute_BroadcastWaterDetectedEnd(UObject? obj)
	{
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)64, "[FKuroWaterDetectedInterfaceHelper.Execute_BroadcastWaterDetectedEnd] UObject为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Execute_BroadcastWaterDetectedEnd_Internal(((UnrealObject)obj).NativePtr);
		}
	}
}
