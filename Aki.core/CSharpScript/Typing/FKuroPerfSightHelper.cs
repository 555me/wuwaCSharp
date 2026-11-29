using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public class FKuroPerfSightHelper
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void UnRegisterTickGroupEvent_Internal();

	public static void UnRegisterTickGroupEvent()
	{
		UnRegisterTickGroupEvent_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void UnRegisterOnFrameBegin_Internal();

	public static void UnRegisterOnFrameBegin()
	{
		UnRegisterOnFrameBegin_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetStrategyById_Internal(int strategyId, int strategyValue);

	public static void SetStrategyById(int strategyId, int strategyValue)
	{
		SetStrategyById_Internal(strategyId, strategyValue);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFlameGraphStrMapSize_Internal(int inSize);

	public static void SetFlameGraphStrMapSize(int inSize)
	{
		SetFlameGraphStrMapSize_Internal(inSize);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFlameGraphQueueSize_Internal(int length);

	public static void SetFlameGraphQueueSize(int length)
	{
		SetFlameGraphQueueSize_Internal(length);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetFlameGraphDropThresholds_Internal(int threshold);

	public static void SetFlameGraphDropThresholds(int threshold)
	{
		SetFlameGraphDropThresholds_Internal(threshold);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void SafePushCall_Internal(char* callGraphName);

	public unsafe static void SafePushCall(string? callGraphName)
	{
		if (callGraphName == null)
		{
			callGraphName = string.Empty;
		}
		fixed (char* callGraphName2 = callGraphName)
		{
			SafePushCall_Internal(callGraphName2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void SafePopCall_Internal(char* callGraphName);

	public unsafe static void SafePopCall(string? callGraphName)
	{
		if (callGraphName == null)
		{
			callGraphName = string.Empty;
		}
		fixed (char* callGraphName2 = callGraphName)
		{
			SafePopCall_Internal(callGraphName2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void RegisterTickGroupEvent_Internal();

	public static void RegisterTickGroupEvent()
	{
		RegisterTickGroupEvent_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void RegisterOnFrameBegin_Internal(in FString callGraphName);

	public unsafe static void RegisterOnFrameBegin(string callGraphName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FString callGraphName2 = FString.AllocTemp(callGraphName);
		RegisterOnFrameBegin_Internal(in callGraphName2);
		FString.NativeDestruct(&callGraphName2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueString_Internal(in FString category, in FString key, in FString value);

	public unsafe static void PostValueString(string category, string key, string value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		FString value2 = FString.AllocTemp(value);
		PostValueString_Internal(in category2, in key2, in value2);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
		FString.NativeDestruct(&value2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueInteger3_Internal(in FString category, in FString key, int valueA, int valueB, int valueC);

	public unsafe static void PostValueInteger3(string category, string key, int valueA, int valueB, int valueC)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueInteger3_Internal(in category2, in key2, valueA, valueB, valueC);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueInteger2_Internal(in FString category, in FString key, int valueA, int valueB);

	public unsafe static void PostValueInteger2(string category, string key, int valueA, int valueB)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueInteger2_Internal(in category2, in key2, valueA, valueB);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueInteger1_Internal(in FString category, in FString key, int valueA);

	public unsafe static void PostValueInteger1(string category, string key, int valueA)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueInteger1_Internal(in category2, in key2, valueA);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueFloat3_Internal(in FString category, in FString key, float valueA, float valueB, float valueC);

	public unsafe static void PostValueFloat3(string category, string key, float valueA, float valueB, float valueC)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueFloat3_Internal(in category2, in key2, valueA, valueB, valueC);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueFloat2_Internal(in FString category, in FString key, float valueA, float valueB);

	public unsafe static void PostValueFloat2(string category, string key, float valueA, float valueB)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueFloat2_Internal(in category2, in key2, valueA, valueB);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostValueFloat1_Internal(in FString category, in FString key, float valueA);

	public unsafe static void PostValueFloat1(string category, string key, float valueA)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		FString category2 = FString.AllocTemp(category);
		FString key2 = FString.AllocTemp(key);
		PostValueFloat1_Internal(in category2, in key2, valueA);
		FString.NativeDestruct(&category2, 1);
		FString.NativeDestruct(&key2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PostFrame_Internal(float deltaTime);

	public static void PostFrame(float deltaTime)
	{
		PostFrame_Internal(deltaTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void MarkStartUpFinish_Internal();

	public static void MarkStartUpFinish()
	{
		MarkStartUpFinish_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsOnFrameBeginRegistered_Internal();

	public static bool IsOnFrameBeginRegistered()
	{
		return IsOnFrameBeginRegistered_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsBeginCallGraphCalled_Internal();

	public static bool IsBeginCallGraphCalled()
	{
		return IsBeginCallGraphCalled_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void EndExtTag_Internal(in FString tagName);

	public unsafe static void EndExtTag(string tagName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FString tagName2 = FString.AllocTemp(tagName);
		EndExtTag_Internal(in tagName2);
		FString.NativeDestruct(&tagName2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void EndCallGraph_Internal(char* name);

	public unsafe static void EndCallGraph(string? name)
	{
		if (name == null)
		{
			name = string.Empty;
		}
		fixed (char* name2 = name)
		{
			EndCallGraph_Internal(name2);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void EnableTimedReport_Internal();

	public static void EnableTimedReport()
	{
		EnableTimedReport_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void BeginExtTag_Internal(in FString tagName);

	public unsafe static void BeginExtTag(string tagName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FString tagName2 = FString.AllocTemp(tagName);
		BeginExtTag_Internal(in tagName2);
		FString.NativeDestruct(&tagName2, 1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void BeginCallGraph_Internal(char* name);

	public unsafe static void BeginCallGraph(string? name)
	{
		if (name == null)
		{
			name = string.Empty;
		}
		fixed (char* name2 = name)
		{
			BeginCallGraph_Internal(name2);
		}
	}
}
