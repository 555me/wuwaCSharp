using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSubMeshFreeze.TsAnimNotifyStateSubMeshFreeze_C")]
public class TsAnimNotifyStateSubMeshFreeze : UKuroAnimNotifyState, IUnrealUObject, IUnrealObject
{
	private const float INTERRUPT_THRESHOLD = 0.05f;

	private HashSet<USkeletalMeshComponent> ActivateSet = new HashSet<USkeletalMeshComponent>();

	private Dictionary<USkeletalMeshComponent, double> BeginTimeMap = new Dictionary<USkeletalMeshComponent, double>();

	private Dictionary<USkeletalMeshComponent, float> TotalDurationMap = new Dictionary<USkeletalMeshComponent, float>();

	private Dictionary<USkeletalMeshComponent, TimerHandle?> SnapshotTimerMap = new Dictionary<USkeletalMeshComponent, TimerHandle>();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSubMeshFreeze.TsAnimNotifyStateSubMeshFreeze_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MeshName;

	private static int __PropertyOffset_开始是否可见;

	private static int __PropertyOffset_开始材质;

	private static int __PropertyOffset_开始特效;

	private TSoftObjectPtr<UEffectModelBase>? _开始特效;

	private static int __PropertyOffset_结束是否可见;

	private static int __PropertyOffset_结束材质;

	private static int __PropertyOffset_结束特效;

	private TSoftObjectPtr<UEffectModelBase>? _结束特效;

	private static int __PropertyOffset_是否冻结;

	private static int __PropertyOffset_快照延迟时间;

	private static int __PropertyOffset_EnableTag;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string MeshName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeshName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 开始是否可见
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开始是否可见);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开始是否可见) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? 开始材质
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_开始材质));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_开始材质), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> 开始特效
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _开始特效 ?? (_开始特效 = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_开始特效, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_开始特效, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 结束是否可见
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束是否可见);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_结束是否可见) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? 结束材质
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_结束材质));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_结束材质), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UEffectModelBase> 结束特效
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _结束特效 ?? (_结束特效 = new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_结束特效, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_结束特效, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否冻结
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否冻结);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否冻结) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 快照延迟时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_快照延迟时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_快照延迟时间) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag EnableTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTag), value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateSet == null)
		{
			ActivateSet = new HashSet<USkeletalMeshComponent>();
		}
		if (BeginTimeMap == null)
		{
			BeginTimeMap = new Dictionary<USkeletalMeshComponent, double>();
		}
		if (TotalDurationMap == null)
		{
			TotalDurationMap = new Dictionary<USkeletalMeshComponent, float>();
		}
		if (SnapshotTimerMap == null)
		{
			SnapshotTimerMap = new Dictionary<USkeletalMeshComponent, TimerHandle>();
		}
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return false;
		}
		Entity entityNoBlueprint = (val as TsBaseCharacter).GetEntityNoBlueprint();
		SubMeshComponent subMeshComp = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<SubMeshComponent>() : null);
		if (subMeshComp == null)
		{
			return false;
		}
		if (EnableTag.TagName != FName.op_Implicit("None"))
		{
			BaseTagComponent baseTagComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent == null)
			{
				return false;
			}
			if (!baseTagComponent.HasTag(GameplayTagExtensions.TagId(EnableTag)))
			{
				return false;
			}
		}
		ActivateSet.Add(meshComp);
		BeginTimeMap[meshComp] = Time.Instance.NowSeconds;
		TotalDurationMap[meshComp] = totalDuration;
		subMeshComp.ShowSubMeshWithEffect(MeshName, 开始是否可见, 开始材质, 开始特效);
		subMeshComp.SnapshotSubMesh(MeshName);
		if (快照延迟时间 > 0f)
		{
			string meshName = MeshName;
			USkeletalMeshComponent capturedMeshComp = meshComp;
			TimerHandle value = TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				subMeshComp.SnapshotSubMesh(meshName);
				SnapshotTimerMap.Remove(capturedMeshComp);
			}), 快照延迟时间 * 1000f, (Stat)null, (string)null, true, 1f);
			SnapshotTimerMap[meshComp] = value;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		HashSet<USkeletalMeshComponent> activateSet = ActivateSet;
		if (activateSet == null || !activateSet.Contains(meshComp))
		{
			return false;
		}
		ActivateSet.Remove(meshComp);
		if (SnapshotTimerMap.TryGetValue(meshComp, out TimerHandle value) && value != null)
		{
			TimerSystem.Instance.Remove(value);
			SnapshotTimerMap.Remove(meshComp);
		}
		double num = (BeginTimeMap.TryGetValue(meshComp, out var value2) ? value2 : Time.Instance.NowSeconds);
		float num2 = (TotalDurationMap.TryGetValue(meshComp, out var value3) ? value3 : 0f);
		BeginTimeMap.Remove(meshComp);
		TotalDurationMap.Remove(meshComp);
		double num3 = Time.Instance.NowSeconds - num;
		bool flag = num2 > 0f && (double)num2 - num3 > 0.05000000074505806;
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (!(val is TsBaseCharacter))
		{
			return false;
		}
		Entity? entityNoBlueprint = (val as TsBaseCharacter).GetEntityNoBlueprint();
		SubMeshComponent subMeshComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<SubMeshComponent>() : null);
		if (subMeshComponent == null)
		{
			return false;
		}
		if (flag && 是否冻结)
		{
			subMeshComponent.FreezeSubMeshWithEffect(MeshName, 结束是否可见, 结束材质, 结束特效);
		}
		else
		{
			subMeshComponent.PlaySubMeshEffectOnly(MeshName, 结束是否可见, 结束材质, 结束特效);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "子Mesh冻结控制";
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateSubMeshFreeze.TsAnimNotifyStateSubMeshFreeze_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateSubMeshFreeze()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateSubMeshFreeze(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateSubMeshFreeze(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBegin(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEnd(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName());
	}
}
