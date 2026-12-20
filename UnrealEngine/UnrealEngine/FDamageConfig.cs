#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.DamageConfig")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 168)]
public class FDamageConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplayUI.DamageConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaxDamagePerFrame;

	internal static int __PropertyOffset_MinDamageOffsetScale;

	internal static int __PropertyOffset_MaxDamageOffsetScale;

	internal static int __PropertyOffset_MinDamageOffsetDistSquared;

	internal static int __PropertyOffset_MaxDamageOffsetDistSquared;

	internal static int __PropertyOffset_PcFontSizeScale;

	internal static int __PropertyOffset_MobileFontSizeScale;

	internal static int __PropertyOffset_CritOffsetScale;

	internal static int __PropertyOffset_AnimTime;

	internal static int __PropertyOffset_CritAnimTime;

	internal static int __PropertyOffset_CritEffectTime;

	internal static int __PropertyOffset_CureDamageId;

	internal static int __PropertyOffset_ShieldDamageId;

	internal static int __PropertyOffset_ImmunityDamageId;

	internal static int __PropertyOffset_AtkDamageId;

	internal static int __PropertyOffset_SpecialElement1DamageId;

	internal static int __PropertyOffset_SpecialElement2DamageId;

	internal static int __PropertyOffset_SpecialElement3DamageId;

	internal static int __PropertyOffset_SpecialElement4DamageId;

	internal static int __PropertyOffset_SpecialElement5DamageId;

	internal static int __PropertyOffset_MergeDurationByDamageId;

	private TMap<int, float>? _MergeDurationByDamageId;

	internal static int __PropertyOffset_EnableCompactNumberFormat;

	internal static int __PropertyOffset_DamageFormatType;

	internal static int __PropertyOffset_ValidTime;

	public unsafe int MaxDamagePerFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxDamagePerFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxDamagePerFrame) = value;
		}
	}

	public unsafe float MinDamageOffsetScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDamageOffsetScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDamageOffsetScale) = value;
		}
	}

	public unsafe float MaxDamageOffsetScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDamageOffsetScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDamageOffsetScale) = value;
		}
	}

	public unsafe int MinDamageOffsetDistSquared
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinDamageOffsetDistSquared);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinDamageOffsetDistSquared) = value;
		}
	}

	public unsafe int MaxDamageOffsetDistSquared
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxDamageOffsetDistSquared);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxDamageOffsetDistSquared) = value;
		}
	}

	public unsafe float PcFontSizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PcFontSizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PcFontSizeScale) = value;
		}
	}

	public unsafe float MobileFontSizeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MobileFontSizeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MobileFontSizeScale) = value;
		}
	}

	public unsafe float CritOffsetScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CritOffsetScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CritOffsetScale) = value;
		}
	}

	public unsafe float AnimTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimTime) = value;
		}
	}

	public unsafe float CritAnimTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CritAnimTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CritAnimTime) = value;
		}
	}

	public unsafe float CritEffectTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CritEffectTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CritEffectTime) = value;
		}
	}

	public unsafe int CureDamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CureDamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CureDamageId) = value;
		}
	}

	public unsafe int ShieldDamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ShieldDamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ShieldDamageId) = value;
		}
	}

	public unsafe int ImmunityDamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ImmunityDamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ImmunityDamageId) = value;
		}
	}

	public unsafe int AtkDamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AtkDamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AtkDamageId) = value;
		}
	}

	public unsafe int SpecialElement1DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpecialElement1DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpecialElement1DamageId) = value;
		}
	}

	public unsafe int SpecialElement2DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpecialElement2DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpecialElement2DamageId) = value;
		}
	}

	public unsafe int SpecialElement3DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpecialElement3DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpecialElement3DamageId) = value;
		}
	}

	public unsafe int SpecialElement4DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpecialElement4DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpecialElement4DamageId) = value;
		}
	}

	public unsafe int SpecialElement5DamageId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SpecialElement5DamageId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SpecialElement5DamageId) = value;
		}
	}

	public TMap<int, float> MergeDurationByDamageId
	{
		get
		{
			FastCheckIsValid();
			return _MergeDurationByDamageId ?? (_MergeDurationByDamageId = new TMap<int, float>(NativePtr + __PropertyOffset_MergeDurationByDamageId, MemoryOwner ?? this));
		}
		set
		{
			MergeDurationByDamageId.CopyAssign(value);
		}
	}

	public unsafe bool EnableCompactNumberFormat
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnableCompactNumberFormat);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnableCompactNumberFormat) = value;
		}
	}

	public unsafe EDamageFormatType DamageFormatType
	{
		get
		{
			return *(EDamageFormatType*)(NativePtr + __PropertyOffset_DamageFormatType);
		}
		set
		{
			*(EDamageFormatType*)(NativePtr + __PropertyOffset_DamageFormatType) = value;
		}
	}

	public unsafe float ValidTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ValidTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ValidTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplayUI.DamageConfig", ref _ScriptStructPtr);
	}

	public FDamageConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FDamageConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDamageConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FDamageConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FDamageConfig(Pointer, MemoryOwner);
	}
}
