using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStopEffectFromEntity.AnimNotifyStopEffectFromEntity_C")]
public class AnimNotifyStopEffectFromEntity : UKuroEffectMakerAN, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly Stat NotifyStat = Stat.Create("AnimNotifyStopEffectFromEntity_K2_Notify", "", "");

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStopEffectFromEntity.AnimNotifyStopEffectFromEntity_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_EffectDataAssetRef;

	private TSoftObjectPtr<UEffectModelBase>? _EffectDataAssetRef;

	private static int __PropertyOffset_Immediately;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> EffectDataAssetRef
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectDataAssetRef ?? (_EffectDataAssetRef = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectDataAssetRef, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_EffectDataAssetRef, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Immediately
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Immediately);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Immediately) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(AnimNotifyStopEffectFromEntity) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		int num = 0;
		if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter && ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null) != null)
		{
			CharacterActorComponent? characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
			num = ((characterActorComponent2 != null) ? ((ObjectBase)((EntityComponent)characterActorComponent2).Entity).Id : 0);
		}
		else
		{
			AEffectSystemActor val = (AEffectSystemActor)(object)((owner is AEffectSystemActor) ? owner : null);
			if (val != null)
			{
				num = val.GetOwnerEntityId();
			}
		}
		if (num == 0)
		{
			return true;
		}
		string text = ((FSoftObjectPtr)EffectDataAssetRef).ToAssetPathName();
		if (text == null)
		{
			return true;
		}
		UKuroEffectSystemFunctionLibrary.StopEffectFromEntity(num, FName.op_Implicit(text), Immediately);
		return true;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/AnimNotify/AnimNotifyStopEffectFromEntity.AnimNotifyStopEffectFromEntity_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyStopEffectFromEntity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyStopEffectFromEntity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyStopEffectFromEntity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
