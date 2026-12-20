using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishDistanceLODSettings")]
[UnrealStructLayout(36, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 36)]
public class FKuroNiagaraFishDistanceLODSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishDistanceLODSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bEnabled;

	internal static int __PropertyOffset_MediumDistance;

	internal static int __PropertyOffset_FarDistance;

	internal static int __PropertyOffset_Hysteresis;

	internal static int __PropertyOffset_MediumRate;

	internal static int __PropertyOffset_FarRate;

	internal static int __PropertyOffset_bReduceWhenOffscreen;

	internal static int __PropertyOffset_OffscreenRate;

	internal static int __PropertyOffset_OffscreenDelay;

	public unsafe bool bEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnabled) = value;
		}
	}

	public unsafe float MediumDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MediumDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MediumDistance) = value;
		}
	}

	public unsafe float FarDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FarDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FarDistance) = value;
		}
	}

	public unsafe float Hysteresis
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Hysteresis);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Hysteresis) = value;
		}
	}

	public unsafe float MediumRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MediumRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MediumRate) = value;
		}
	}

	public unsafe float FarRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FarRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FarRate) = value;
		}
	}

	public unsafe bool bReduceWhenOffscreen
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReduceWhenOffscreen);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReduceWhenOffscreen) = value;
		}
	}

	public unsafe float OffscreenRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OffscreenRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OffscreenRate) = value;
		}
	}

	public unsafe float OffscreenDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OffscreenDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OffscreenDelay) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishDistanceLODSettings", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishDistanceLODSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishDistanceLODSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishDistanceLODSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishDistanceLODSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishDistanceLODSettings(Pointer, MemoryOwner);
	}
}
