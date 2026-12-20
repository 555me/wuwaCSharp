using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCharacterConfigHelperParam.SCharacterConfigHelperParam")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterConfigHelperParam : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCharacterConfigHelperParam.SCharacterConfigHelperParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActivateTags;

	private FGameplayTagContainer? _ActivateTags;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_附加模式;

	internal static int __PropertyOffset_DataBag数据;

	public FGameplayTagContainer ActivateTags
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ActivateTags;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ActivateTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_ActivateTags = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ActivateTags, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe EConfigApplyTypeNew 附加模式
	{
		get
		{
			return (EConfigApplyTypeNew)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_附加模式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_附加模式) = (sbyte)(int)value;
		}
	}

	public unsafe UKuroDataBag? DataBag数据
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroDataBag>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DataBag数据));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DataBag数据), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCharacterConfigHelperParam.SCharacterConfigHelperParam", ref _ScriptStructPtr));
	}

	public SCharacterConfigHelperParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterConfigHelperParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterConfigHelperParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterConfigHelperParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterConfigHelperParam(Pointer, MemoryOwner);
	}
}
