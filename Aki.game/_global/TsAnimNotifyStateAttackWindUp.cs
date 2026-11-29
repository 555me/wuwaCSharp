using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttackWindUp.TsAnimNotifyStateAttackWindUp_C")]
public class TsAnimNotifyStateAttackWindUp : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static Dictionary<int, int> entityEffectMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttackWindUp.TsAnimNotifyStateAttackWindUp_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Info;

	private SCounterWindupAttack? _Info;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCounterWindupAttack Info
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Info ?? (_Info = new SCounterWindupAttack(((UnrealObject)this).NativePtr + __PropertyOffset_Info, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterWindupAttack.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Info, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	static TsAnimNotifyStateAttackWindUp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		entityEffectMap = new Dictionary<int, int>();
	}

	public static void ResetStaticDefaultValue()
	{
		entityEffectMap = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAttackWindUp) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Info == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter)?.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		CharacterHitComponent component = entity.GetComponent<CharacterHitComponent>();
		BaseBuffComponent component2 = entity.GetComponent<BaseBuffComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		long? num = component2?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
		component.SetWindupAttackInfo(Info, num.GetValueOrDefault());
		component.SetCounterAttackEndTime(totalDuration);
		TSoftObjectPtr<UEffectModelBase> effect = Info.Effect;
		SkeletalMeshEffectContext skeletalMeshEffectContext;
		if (ObjectUtils.SoftObjectReferenceValid<UEffectModelBase>(effect))
		{
			skeletalMeshEffectContext = null;
			if (owner is TsBaseCharacter)
			{
				CharacterActorComponent? characterActorComponent2 = (owner as TsBaseCharacter).CharacterActorComponent;
				if (((characterActorComponent2 != null) ? ((EntityComponent)characterActorComponent2).Entity : null) != null)
				{
					CharacterActorComponent? characterActorComponent3 = (owner as TsBaseCharacter).CharacterActorComponent;
					skeletalMeshEffectContext = new SkeletalMeshEffectContext((characterActorComponent3 != null) ? new int?(((ObjectBase)((EntityComponent)characterActorComponent3).Entity).Id) : ((int?)null));
					goto IL_012a;
				}
			}
			skeletalMeshEffectContext = new SkeletalMeshEffectContext();
			goto IL_012a;
		}
		goto IL_01c5;
		IL_012a:
		skeletalMeshEffectContext.SkeletalMeshComp = meshComp;
		skeletalMeshEffectContext.SourceObject = (UObject?)(object)owner;
		skeletalMeshEffectContext.CreateFromType = EEffectCreateFromType.An;
		string path = ((FSoftObjectPtr)effect).ToAssetPathName();
		FTransformDouble socketTransform = characterActorComponent.GetSocketTransform(Info.SocketName);
		int num2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(socketTransform), path, "[TsAnimNotifyStateAttackWindUp.K2_NotifyBegin]", skeletalMeshEffectContext, EEffectType.Fight);
		entityEffectMap.Add(((ObjectBase)entity).Id, num2);
		if (Info.EffectAttach)
		{
			SetupEffectTransform(EffectSystem.Instance.GetEffectActor(num2), characterActorComponent.SkeletalMesh);
		}
		goto IL_01c5;
		IL_01c5:
		return true;
	}

	private void SetupEffectTransform(object effectActor, USkeletalMeshComponent meshComp)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		object obj = ((effectActor is AActor) ? effectActor : null);
		if (obj != null)
		{
			((AActor)obj).K2_AttachToComponent((USceneComponent)(object)meshComp, Info.SocketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		}
		FTransformDouble val = UKismetMathLibrary.Conv_TransformToTransformDouble(Info.RelativeTransform);
		FHitResult val2 = new FHitResult();
		if (obj != null)
		{
			((AActor)obj).D_K2_SetActorRelativeTransform(ref val, false, ref val2, true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAttackWindUp) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if ((UnrealScriptStructProxy)(object)Info == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (((UActorComponent)meshComp).GetOwner() as TsBaseCharacter)?.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		Entity entity = ((EntityComponent)characterActorComponent).Entity;
		CharacterHitComponent component = entity.GetComponent<CharacterHitComponent>();
		CharacterSkillComponent component2 = entity.GetComponent<CharacterSkillComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid || component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		component.WindupAttackEnd();
		if (entityEffectMap.TryGetValue(((ObjectBase)entity).Id, out var value))
		{
			EffectSystem.Instance.StopEffectById(value, "[TsAnimNotifyStateAttackWindUp.K2_NotifyEnd]", immediately: false);
			entityEffectMap.Remove(((ObjectBase)entity).Id);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateAttackWindUp) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "前摇配置";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateAttackWindUp.TsAnimNotifyStateAttackWindUp_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateAttackWindUp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateAttackWindUp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateAttackWindUp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
