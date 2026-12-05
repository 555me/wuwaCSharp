using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Vehicle.Motor.Data;

[UnrealObjectPath("/Game/Aki/Character/Vehicle/Motor/Data/SMotorConfigs.SMotorConfigs")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMotorConfigs : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Vehicle/Motor/Data/SMotorConfigs.SMotorConfigs";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActivateTags;

	private FGameplayTagContainer? _ActivateTags;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_VarNames;

	private TArray<TEnumAsByte<EMotorPropertyName>>? _VarNames;

	internal static int __PropertyOffset_Configs;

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

	public TArray<TEnumAsByte<EMotorPropertyName>> VarNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VarNames ?? (_VarNames = new TArray<TEnumAsByte<EMotorPropertyName>>(((UnrealObject)this).NativePtr + __PropertyOffset_VarNames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EMotorPropertyName>>(VarNames, value);
		}
	}

	public unsafe UMotorcycleConfigs? Configs
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMotorcycleConfigs>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Configs));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Configs), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Vehicle/Motor/Data/SMotorConfigs.SMotorConfigs", ref _ScriptStructPtr));
	}

	public SMotorConfigs()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMotorConfigs(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMotorConfigs(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorConfigs(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorConfigs(Pointer, MemoryOwner);
	}
}
