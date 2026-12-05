using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.WuWaGo;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/WuWaGo/SWuWaGoRoleAnim.SWuWaGoRoleAnim")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SWuWaGoRoleAnim : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/WuWaGo/SWuWaGoRoleAnim.SWuWaGoRoleAnim";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Attack;

	private TArray<TSoftObjectPtr<UAnimMontage>>? _Attack;

	internal static int __PropertyOffset_Death;

	private TArray<TSoftObjectPtr<UAnimMontage>>? _Death;

	internal static int __PropertyOffset_BeHit;

	private TArray<TSoftObjectPtr<UAnimMontage>>? _BeHit;

	internal static int __PropertyOffset_Climb;

	private TMap<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>>? _Climb;

	public TArray<TSoftObjectPtr<UAnimMontage>> Attack
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Attack ?? (_Attack = new TArray<TSoftObjectPtr<UAnimMontage>>(((UnrealObject)this).NativePtr + __PropertyOffset_Attack, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UAnimMontage>>(Attack, value);
		}
	}

	public TArray<TSoftObjectPtr<UAnimMontage>> Death
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Death ?? (_Death = new TArray<TSoftObjectPtr<UAnimMontage>>(((UnrealObject)this).NativePtr + __PropertyOffset_Death, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UAnimMontage>>(Death, value);
		}
	}

	public TArray<TSoftObjectPtr<UAnimMontage>> BeHit
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BeHit ?? (_BeHit = new TArray<TSoftObjectPtr<UAnimMontage>>(((UnrealObject)this).NativePtr + __PropertyOffset_BeHit, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TSoftObjectPtr<UAnimMontage>>(BeHit, value);
		}
	}

	public TMap<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>> Climb
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Climb ?? (_Climb = new TMap<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>>(((UnrealObject)this).NativePtr + __PropertyOffset_Climb, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EWuWaGoClimbMontage>, TSoftObjectPtr<UAnimMontage>>(Climb, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/WuWaGo/SWuWaGoRoleAnim.SWuWaGoRoleAnim", ref _ScriptStructPtr));
	}

	public SWuWaGoRoleAnim()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SWuWaGoRoleAnim(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SWuWaGoRoleAnim(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SWuWaGoRoleAnim(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SWuWaGoRoleAnim(Pointer, MemoryOwner);
	}
}
