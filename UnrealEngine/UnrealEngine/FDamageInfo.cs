using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayUI.DamageInfo")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FDamageInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplayUI.DamageInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Damage;

	internal static int __PropertyOffset_DamageConfigId;

	internal static int __PropertyOffset_DamagePosition;

	internal static int __PropertyOffset_bOwnPlayer;

	internal static int __PropertyOffset_bCrit;

	internal static int __PropertyOffset_bCure;

	internal static int __PropertyOffset_DamageText;

	internal static int __PropertyOffset_ExpiredTime;

	internal static int __PropertyOffset_bUseLGUIPos;

	internal static int __PropertyOffset_LGUIPos;

	public unsafe int Damage
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Damage);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Damage) = value;
		}
	}

	public unsafe int DamageConfigId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DamageConfigId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DamageConfigId) = value;
		}
	}

	public unsafe FVectorDouble DamagePosition
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_DamagePosition);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_DamagePosition) = value;
		}
	}

	public unsafe bool bOwnPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOwnPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOwnPlayer) = value;
		}
	}

	public unsafe bool bCrit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCrit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCrit) = value;
		}
	}

	public unsafe bool bCure
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCure);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCure) = value;
		}
	}

	public unsafe string DamageText
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DamageText));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DamageText), value);
		}
	}

	public unsafe float ExpiredTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExpiredTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExpiredTime) = value;
		}
	}

	public unsafe bool bUseLGUIPos
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseLGUIPos);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseLGUIPos) = value;
		}
	}

	public unsafe FVector2D LGUIPos
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_LGUIPos);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_LGUIPos) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplayUI.DamageInfo", ref _ScriptStructPtr);
	}

	public FDamageInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FDamageInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDamageInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FDamageInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FDamageInfo(Pointer, MemoryOwner);
	}
}
