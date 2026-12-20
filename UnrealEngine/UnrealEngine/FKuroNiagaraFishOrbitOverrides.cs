using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishOrbitOverrides")]
[UnrealStructLayout(56, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FKuroNiagaraFishOrbitOverrides : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishOrbitOverrides";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bOverride_Speed;

	internal static int __PropertyOffset_Speed;

	internal static int __PropertyOffset_bOverride_Direction;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_bOverride_TrackWidth;

	internal static int __PropertyOffset_TrackWidth;

	internal static int __PropertyOffset_bOverride_TrackHeight;

	internal static int __PropertyOffset_TrackHeight;

	internal static int __PropertyOffset_bOverride_CaptureStrength;

	internal static int __PropertyOffset_CaptureStrength;

	internal static int __PropertyOffset_bOverride_FillPath;

	internal static int __PropertyOffset_bFillPath;

	internal static int __PropertyOffset_bOverride_SpacingJitter;

	internal static int __PropertyOffset_SpacingJitter;

	internal static int __PropertyOffset_bOverride_FleeWhileOrbiting;

	internal static int __PropertyOffset_bFleeWhileOrbiting;

	internal static int __PropertyOffset_bOverride_OpenFadeDistance;

	internal static int __PropertyOffset_OpenFadeDistance;

	public unsafe bool bOverride_Speed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_Speed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_Speed) = value;
		}
	}

	public unsafe float Speed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	public unsafe bool bOverride_Direction
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_Direction);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_Direction) = value;
		}
	}

	public unsafe float Direction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Direction) = value;
		}
	}

	public unsafe bool bOverride_TrackWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_TrackWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_TrackWidth) = value;
		}
	}

	public unsafe float TrackWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackWidth) = value;
		}
	}

	public unsafe bool bOverride_TrackHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_TrackHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_TrackHeight) = value;
		}
	}

	public unsafe float TrackHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackHeight) = value;
		}
	}

	public unsafe bool bOverride_CaptureStrength
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_CaptureStrength);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_CaptureStrength) = value;
		}
	}

	public unsafe float CaptureStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaptureStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaptureStrength) = value;
		}
	}

	public unsafe bool bOverride_FillPath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FillPath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FillPath) = value;
		}
	}

	public unsafe bool bFillPath
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFillPath);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFillPath) = value;
		}
	}

	public unsafe bool bOverride_SpacingJitter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SpacingJitter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SpacingJitter) = value;
		}
	}

	public unsafe float SpacingJitter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpacingJitter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpacingJitter) = value;
		}
	}

	public unsafe bool bOverride_FleeWhileOrbiting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FleeWhileOrbiting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FleeWhileOrbiting) = value;
		}
	}

	public unsafe bool bFleeWhileOrbiting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFleeWhileOrbiting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFleeWhileOrbiting) = value;
		}
	}

	public unsafe bool bOverride_OpenFadeDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_OpenFadeDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_OpenFadeDistance) = value;
		}
	}

	public unsafe float OpenFadeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OpenFadeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OpenFadeDistance) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishOrbitOverrides", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishOrbitOverrides()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishOrbitOverrides(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishOrbitOverrides(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishOrbitOverrides(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishOrbitOverrides(Pointer, MemoryOwner);
	}
}
