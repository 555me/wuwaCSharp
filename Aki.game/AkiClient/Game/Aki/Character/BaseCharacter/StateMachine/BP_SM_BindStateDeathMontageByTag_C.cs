using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateDeathMontageByTag.BP_SM_BindStateDeathMontageByTag_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_BindStateDeathMontageByTag_C : UASMBindState, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateDeathMontageByTag.BP_SM_BindStateDeathMontageByTag_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MontageTags;

	private TArray<FGameplayTag>? _MontageTags;

	internal static int __PropertyOffset_TagMontageNames;

	private TArray<string>? _TagMontageNames;

	public TArray<FGameplayTag> MontageTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MontageTags ?? (_MontageTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_MontageTags, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(MontageTags, value);
		}
	}

	public TArray<string> TagMontageNames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagMontageNames ?? (_TagMontageNames = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_TagMontageNames, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(TagMontageNames, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateDeathMontageByTag.BP_SM_BindStateDeathMontageByTag_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_BindStateDeathMontageByTag_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_BindStateDeathMontageByTag_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_BindStateDeathMontageByTag_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
