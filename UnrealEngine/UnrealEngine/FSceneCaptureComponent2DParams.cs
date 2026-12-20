using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SceneCaptureComponent2DParams")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FSceneCaptureComponent2DParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SceneCaptureComponent2DParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CaptureInterval;

	internal static int __PropertyOffset_CaptureMaxRTSize;

	internal static int __PropertyOffset_CaptureMaxRTSizeXScale;

	internal static int __PropertyOffset_CaptureMaxRTSizeYScale;

	internal static int __PropertyOffset_MaxViewDistanceOverride;

	internal static int __PropertyOffset_bEnableCapture;

	internal static byte __PropertyMask_bEnableCapture;

	internal static int __PropertyOffset_bCaptureSkeletal;

	internal static byte __PropertyMask_bCaptureSkeletal;

	internal static int __PropertyOffset_bCaptureDynamicShadows;

	internal static byte __PropertyMask_bCaptureDynamicShadows;

	internal static int __PropertyOffset_bCaptureParticles;

	internal static byte __PropertyMask_bCaptureParticles;

	public unsafe float CaptureInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaptureInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaptureInterval) = value;
		}
	}

	public unsafe int CaptureMaxRTSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSize) = value;
		}
	}

	public unsafe int CaptureMaxRTSizeXScale
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeXScale);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeXScale) = value;
		}
	}

	public unsafe int CaptureMaxRTSizeYScale
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeYScale);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeYScale) = value;
		}
	}

	public unsafe float MaxViewDistanceOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxViewDistanceOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxViewDistanceOverride) = value;
		}
	}

	public unsafe bool bEnableCapture
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCapture) & __PropertyMask_bEnableCapture) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCapture) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCapture) & ~__PropertyMask_bEnableCapture) | (value ? __PropertyMask_bEnableCapture : 0));
		}
	}

	public unsafe bool bCaptureSkeletal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureSkeletal) & __PropertyMask_bCaptureSkeletal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureSkeletal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureSkeletal) & ~__PropertyMask_bCaptureSkeletal) | (value ? __PropertyMask_bCaptureSkeletal : 0));
		}
	}

	public unsafe bool bCaptureDynamicShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureDynamicShadows) & __PropertyMask_bCaptureDynamicShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureDynamicShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureDynamicShadows) & ~__PropertyMask_bCaptureDynamicShadows) | (value ? __PropertyMask_bCaptureDynamicShadows : 0));
		}
	}

	public unsafe bool bCaptureParticles
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureParticles) & __PropertyMask_bCaptureParticles) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureParticles) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureParticles) & ~__PropertyMask_bCaptureParticles) | (value ? __PropertyMask_bCaptureParticles : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SceneCaptureComponent2DParams", ref _ScriptStructPtr);
	}

	public FSceneCaptureComponent2DParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSceneCaptureComponent2DParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSceneCaptureComponent2DParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSceneCaptureComponent2DParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSceneCaptureComponent2DParams(Pointer, MemoryOwner);
	}
}
