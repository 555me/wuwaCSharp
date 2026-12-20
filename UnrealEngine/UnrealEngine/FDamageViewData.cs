using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.DamageViewData")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FDamageViewData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplayUI.DamageViewData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConfigId;

	internal static int __PropertyOffset_MinRandomOffsetX;

	internal static int __PropertyOffset_MinRandomOffsetY;

	internal static int __PropertyOffset_MaxRandomOffsetX;

	internal static int __PropertyOffset_MaxRandomOffsetY;

	internal static int __PropertyOffset_TextColor;

	internal static int __PropertyOffset_CritTextColor;

	internal static int __PropertyOffset_OutlineColor;

	internal static int __PropertyOffset_CritOutlineColor;

	internal static int __PropertyOffset_CritNiagaraType;

	internal static int __PropertyOffset_OwnDamageAnimType;

	internal static int __PropertyOffset_OwnCritDamageAnimType;

	internal static int __PropertyOffset_MonsterDamageAnimType;

	internal static int __PropertyOffset_MonsterCritDamageAnimType;

	internal static int __PropertyOffset_TextDamageAnimType;

	internal static int __PropertyOffset_IconPath;

	internal static int __PropertyOffset_IconScale;

	public unsafe int ConfigId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ConfigId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ConfigId) = value;
		}
	}

	public unsafe int MinRandomOffsetX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinRandomOffsetX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinRandomOffsetX) = value;
		}
	}

	public unsafe int MinRandomOffsetY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinRandomOffsetY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinRandomOffsetY) = value;
		}
	}

	public unsafe int MaxRandomOffsetX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxRandomOffsetX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxRandomOffsetX) = value;
		}
	}

	public unsafe int MaxRandomOffsetY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxRandomOffsetY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxRandomOffsetY) = value;
		}
	}

	public unsafe FColor TextColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_TextColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_TextColor) = value;
		}
	}

	public unsafe FColor CritTextColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CritTextColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CritTextColor) = value;
		}
	}

	public unsafe FColor OutlineColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_OutlineColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_OutlineColor) = value;
		}
	}

	public unsafe FColor CritOutlineColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CritOutlineColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CritOutlineColor) = value;
		}
	}

	public unsafe int CritNiagaraType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CritNiagaraType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CritNiagaraType) = value;
		}
	}

	public unsafe int OwnDamageAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OwnDamageAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OwnDamageAnimType) = value;
		}
	}

	public unsafe int OwnCritDamageAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OwnCritDamageAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OwnCritDamageAnimType) = value;
		}
	}

	public unsafe int MonsterDamageAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MonsterDamageAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MonsterDamageAnimType) = value;
		}
	}

	public unsafe int MonsterCritDamageAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MonsterCritDamageAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MonsterCritDamageAnimType) = value;
		}
	}

	public unsafe int TextDamageAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TextDamageAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TextDamageAnimType) = value;
		}
	}

	public unsafe string IconPath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_IconPath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_IconPath), value);
		}
	}

	public unsafe float IconScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IconScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IconScale) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplayUI.DamageViewData", ref _ScriptStructPtr);
	}

	public FDamageViewData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FDamageViewData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDamageViewData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FDamageViewData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FDamageViewData(Pointer, MemoryOwner);
	}
}
