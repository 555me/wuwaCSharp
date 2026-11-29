using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideMesh.TsAnimNotifyStateHideMesh_C")]
public class TsAnimNotifyStateHideMesh : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static Dictionary<AActor, Dictionary<TsAnimNotifyStateHideMesh, HideMeshParams>>? _actorAnsMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideMesh.TsAnimNotifyStateHideMesh_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ChildMeshName;

	private static int __PropertyOffset_HideChildren;

	private static int __PropertyOffset_HideChildrenActors;

	private static int __PropertyOffset_EndEffect;

	private static int __PropertyOffset_Hide;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string ChildMeshName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChildMeshName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChildMeshName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideChildren
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideChildren);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideChildren) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideChildrenActors
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideChildrenActors);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideChildrenActors) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? EndEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EndEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EndEffect), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Hide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hide) = value;
		}
	}

	static TsAnimNotifyStateHideMesh()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_actorAnsMap = new Dictionary<AActor, Dictionary<TsAnimNotifyStateHideMesh, HideMeshParams>>();
	}

	public static void ResetStaticDefaultValue()
	{
		_actorAnsMap = null;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideMesh) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		UMeshComponent val = null;
		if (string.IsNullOrEmpty(ChildMeshName))
		{
			val = (UMeshComponent)(object)meshComp;
		}
		else
		{
			TArray<UActorComponent> val2 = owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass()));
			for (int num = val2.Num() - 1; num >= 0; num--)
			{
				UActorComponent val3 = val2.Get(num);
				UMeshComponent val4 = (UMeshComponent)(object)((val3 is UMeshComponent) ? val3 : null);
				if (((val4 != null) ? ((UnrealUObject)val4).GetName() : null) == ChildMeshName)
				{
					val = val4;
					break;
				}
			}
		}
		if (val == null)
		{
			return false;
		}
		if (_actorAnsMap == null)
		{
			return false;
		}
		if (!_actorAnsMap.TryGetValue(owner, out Dictionary<TsAnimNotifyStateHideMesh, HideMeshParams> value))
		{
			value = new Dictionary<TsAnimNotifyStateHideMesh, HideMeshParams>();
			_actorAnsMap[owner] = value;
		}
		if (value.TryGetValue(this, out var _))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Mesh", meshComp);
			buffer[1] = ("Anim", animation);
			instance.Error((ELogModule)86, (ELogAuthor)6, "TsAnimNotifyStateHideMesh Error.", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		HideMeshParams hideMeshParams = (value[this] = new HideMeshParams(val));
		Entity val5 = null;
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			val5 = tsBaseCharacter.GetEntityNoBlueprint();
		}
		else if (owner is TsBaseVehicle tsBaseVehicle)
		{
			val5 = tsBaseVehicle.GetEntityNoBlueprint();
		}
		if (owner is TsBaseCharacter || owner is TsBaseVehicle)
		{
			BaseAnimationComponent baseAnimationComponent = ((val5 != null) ? val5.GetComponent<BaseAnimationComponent>() : null);
			if (baseAnimationComponent != null)
			{
				baseAnimationComponent.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.HideMesh, enableAutoCancel: false);
			}
			else
			{
				((val5 != null) ? val5.GetComponent<VehicleAnimationComponent>() : null)?.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.HideMesh, enableAutoCancel: false);
			}
			SubMeshComponent subMeshComponent = ((val5 != null) ? val5.GetComponent<SubMeshComponent>() : null);
			if (subMeshComponent != null)
			{
				hideMeshParams.HideKey = subMeshComponent.SetHideMesh(hideMeshParams.MeshComp, !Hide, HideChildren, HideChildrenActors);
				return true;
			}
		}
		((USceneComponent)val).SetVisibility(!Hide, HideChildren);
		if (HideChildrenActors)
		{
			if (string.IsNullOrEmpty(ChildMeshName))
			{
				TArray<AActor> val6 = new TArray<AActor>();
				owner.GetAllChildActors(ref val6, true);
				for (int num2 = val6.Num() - 1; num2 >= 0; num2--)
				{
					AActor val7 = val6.Get(num2);
					if (!val7.bHidden)
					{
						hideMeshParams.Children.Add(val7);
					}
				}
			}
			else
			{
				TArray<USceneComponent> attachChildren = ((USceneComponent)val).AttachChildren;
				for (int num3 = attachChildren.Num() - 1; num3 >= 0; num3--)
				{
					AActor owner2 = ((UActorComponent)attachChildren.Get(num3)).GetOwner();
					if ((owner2 == null || !owner2.bHidden) && owner2 != null)
					{
						hideMeshParams.Children.Add(owner2);
					}
				}
			}
			foreach (AActor child in hideMeshParams.Children)
			{
				child.SetActorHiddenInGame(Hide);
			}
		}
		return true;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideMesh) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		if (_actorAnsMap == null || !_actorAnsMap.TryGetValue(owner, out Dictionary<TsAnimNotifyStateHideMesh, HideMeshParams> value))
		{
			return false;
		}
		if (!value.TryGetValue(this, out var value2))
		{
			return false;
		}
		value.Remove(this);
		if (value.Count == 0)
		{
			_actorAnsMap.Remove(owner);
		}
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		if (tsBaseCharacter != null || tsBaseVehicle != null)
		{
			Entity val = tsBaseCharacter?.GetEntityNoBlueprint() ?? tsBaseVehicle?.GetEntityNoBlueprint();
			BaseAnimationComponent baseAnimationComponent = ((val != null) ? val.GetComponent<BaseAnimationComponent>() : null);
			if (baseAnimationComponent != null)
			{
				baseAnimationComponent.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.HideMesh);
			}
			else
			{
				((val != null) ? val.GetComponent<VehicleAnimationComponent>() : null)?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.HideMesh);
			}
			if (value2.HideKey != 0)
			{
				SubMeshComponent subMeshComponent = ((val != null) ? val.GetComponent<SubMeshComponent>() : null);
				if (subMeshComponent != null)
				{
					subMeshComponent.SetHideMesh(value2.MeshComp, Hide, HideChildren, HideChildrenActors, value2.HideKey);
					return true;
				}
			}
		}
		((USceneComponent)value2.MeshComp).SetVisibility(Hide, HideChildren);
		if (HideChildrenActors)
		{
			foreach (AActor child in value2.Children)
			{
				child.SetActorHiddenInGame(!Hide);
			}
		}
		if (EndEffect != null)
		{
			(owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent)?.AddMaterialControllerData((UObject?)(object)EndEffect);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateHideMesh) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "隐藏网格体";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateHideMesh.TsAnimNotifyStateHideMesh_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateHideMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateHideMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateHideMesh(nint NativeObjectPtr)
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
