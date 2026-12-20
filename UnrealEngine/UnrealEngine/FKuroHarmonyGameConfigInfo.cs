using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroHarmonyGameConfigInfo")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FKuroHarmonyGameConfigInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.KuroHarmonyGameConfigInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MessageType;

	internal static int __PropertyOffset_MaxPictureQualityLevel;

	internal static int __PropertyOffset_CurrentPictureQualityLevel;

	internal static int __PropertyOffset_MaxFrameRate;

	internal static int __PropertyOffset_CurrentFrameRate;

	internal static int __PropertyOffset_MaxResolution;

	internal static int __PropertyOffset_CurrentResolution;

	internal static int __PropertyOffset_bAntiAliasing;

	internal static int __PropertyOffset_bShadow;

	internal static int __PropertyOffset_bMultithreading;

	internal static int __PropertyOffset_bParticle;

	internal static int __PropertyOffset_bHdMode;

	public unsafe int MessageType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MessageType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MessageType) = value;
		}
	}

	public unsafe int MaxPictureQualityLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxPictureQualityLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxPictureQualityLevel) = value;
		}
	}

	public unsafe int CurrentPictureQualityLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentPictureQualityLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentPictureQualityLevel) = value;
		}
	}

	public unsafe int MaxFrameRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxFrameRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxFrameRate) = value;
		}
	}

	public unsafe int CurrentFrameRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentFrameRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentFrameRate) = value;
		}
	}

	public unsafe string MaxResolution
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MaxResolution));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MaxResolution), value);
		}
	}

	public unsafe string CurrentResolution
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_CurrentResolution));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_CurrentResolution), value);
		}
	}

	public unsafe bool bAntiAliasing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAntiAliasing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAntiAliasing) = value;
		}
	}

	public unsafe bool bShadow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShadow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShadow) = value;
		}
	}

	public unsafe bool bMultithreading
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMultithreading);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMultithreading) = value;
		}
	}

	public unsafe bool bParticle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bParticle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bParticle) = value;
		}
	}

	public unsafe bool bHdMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHdMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHdMode) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.KuroHarmonyGameConfigInfo", ref _ScriptStructPtr);
	}

	public FKuroHarmonyGameConfigInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroHarmonyGameConfigInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroHarmonyGameConfigInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroHarmonyGameConfigInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroHarmonyGameConfigInfo(Pointer, MemoryOwner);
	}
}
