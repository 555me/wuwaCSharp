using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMeshMaterialControllerDataGroup.AnimNotifyAddMeshMaterialControllerDataGroup_C")]
public class AnimNotifyAddMeshMaterialControllerDataGroup : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private class MaterialControllerData
	{
		public int HandleId = -1;

		public BP_MaterialControllerRenderActor_C? RenderActor;

		public CharRenderingComponent? CharRenderingComponent;
	}

	private static Dictionary<USkeletalMeshComponent, Dictionary<UAnimNotifyState, MaterialControllerData>> materialControllerStateHandleMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMeshMaterialControllerDataGroup.AnimNotifyAddMeshMaterialControllerDataGroup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaterialAssetData;

	private static int __PropertyOffset_HideMeshAfterPlay;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerDataGroup_C? MaterialAssetData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerDataGroup_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialAssetData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialAssetData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool HideMeshAfterPlay
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideMeshAfterPlay);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HideMeshAfterPlay) = value;
		}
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
		if (((object)this).GetType() == typeof(AnimNotifyAddMeshMaterialControllerDataGroup) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null)
		{
			return false;
		}
		if (meshComp == null || !((UnrealObject)meshComp).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer[1] = ("动画", animation);
			instance.Error((ELogModule)77, (ELogAuthor)13, "错误：动画Mesh不合法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		((USceneComponent)meshComp).SetHiddenInGame(false, false);
		if (IsAllValid(meshComp, animation))
		{
			AActor owner = ((UActorComponent)meshComp).GetOwner();
			if (owner is TsBaseCharacter)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
				buffer2[1] = ("动画", animation);
				buffer2[2] = ("材质控制器组", MaterialAssetData);
				instance2.Warn((ELogModule)77, (ELogAuthor)26, "材质控制器不应该在角色蓝图上使用此动画通知，请检查动画", (ReadOnlySpan<(string, object)>)buffer2);
			}
			MaterialControllerData materialControllerData = new MaterialControllerData();
			if (owner is AEffectSystemActor)
			{
				materialControllerData.CharRenderingComponent = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
				if (materialControllerData.CharRenderingComponent == null)
				{
					materialControllerData.CharRenderingComponent = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
					materialControllerData.CharRenderingComponent?.Init(ECharacterRenderingType.Effect);
				}
			}
			if (materialControllerData.CharRenderingComponent == null)
			{
				TSubclassOf<AActor> val = TSubclassOf<AActor>.op_Implicit(BP_MaterialControllerRenderActor_C.StaticClass());
				FTransformDouble val2 = owner.D_GetTransform();
				materialControllerData.RenderActor = UKuroRenderingRuntimeBPPluginBPLibrary.D_SpawnActorFromClass((UObject)(object)meshComp, val, ref val2, (ESpawnActorCollisionHandlingMethod)0, (AActor)null, (APawn)null, true) as BP_MaterialControllerRenderActor_C;
				if (materialControllerData.RenderActor != null)
				{
					materialControllerData.RenderActor.RefActor = owner;
					materialControllerData.CharRenderingComponent = materialControllerData.RenderActor.CharRenderingComponent;
					materialControllerData.CharRenderingComponent.Init(ECharacterRenderingType.Default);
					materialControllerData.CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)meshComp);
				}
			}
			if (materialControllerData.CharRenderingComponent == null)
			{
				return false;
			}
			materialControllerData.CharRenderingComponent.SetLogicOwner(owner);
			materialControllerData.HandleId = materialControllerData.CharRenderingComponent.AddMaterialControllerDataGroup((UObject?)(object)MaterialAssetData);
			if (!materialControllerStateHandleMap.TryGetValue(meshComp, out Dictionary<UAnimNotifyState, MaterialControllerData> value))
			{
				value = new Dictionary<UAnimNotifyState, MaterialControllerData>();
				materialControllerStateHandleMap[meshComp] = value;
			}
			value[(UAnimNotifyState)(object)this] = materialControllerData;
			return true;
		}
		return false;
	}

	public bool IsAllValid(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		PD_CharacterControllerDataGroup_C? materialAssetData = MaterialAssetData;
		if (materialAssetData == null || !((UnrealObject)materialAssetData).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer[1] = ("动画", animation);
			instance.Error((ELogModule)77, (ELogAuthor)13, "错误：特效DA不合法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (meshComp == null || !((UnrealObject)meshComp).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer2[1] = ("动画", animation);
			instance2.Error((ELogModule)77, (ELogAuthor)13, "错误：动画Mesh不合法", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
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
		if (((object)this).GetType() == typeof(AnimNotifyAddMeshMaterialControllerDataGroup) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (GlobalData.World == null)
		{
			return false;
		}
		if (meshComp == null)
		{
			return true;
		}
		if (!materialControllerStateHandleMap.TryGetValue(meshComp, out Dictionary<UAnimNotifyState, MaterialControllerData> value))
		{
			return true;
		}
		if (!value.TryGetValue((UAnimNotifyState)(object)this, out var value2))
		{
			return true;
		}
		value.Remove((UAnimNotifyState)(object)this);
		if (value.Count == 0)
		{
			materialControllerStateHandleMap.Remove(meshComp);
		}
		if (value2.CharRenderingComponent != null && value2.HandleId >= 0)
		{
			value2.CharRenderingComponent.RemoveMaterialControllerDataGroup(value2.HandleId);
		}
		if (value2.RenderActor != null)
		{
			value2.CharRenderingComponent.Destroy();
			((AActor)value2.RenderActor).K2_DestroyActor();
		}
		if (HideMeshAfterPlay)
		{
			((USceneComponent)meshComp).SetHiddenInGame(true, false);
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
		if (((object)this).GetType() == typeof(AnimNotifyAddMeshMaterialControllerDataGroup) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		PD_CharacterControllerDataGroup_C? materialAssetData = MaterialAssetData;
		string text = ((materialAssetData != null) ? ((UnrealUObject)materialAssetData).GetName() : null);
		if (!string.IsNullOrEmpty(text))
		{
			return "召唤物/NPC材质控制器组:" + UBlueprintPathsLibrary.GetBaseFilename(text, true);
		}
		return "召唤物/NPC材质控制器组";
	}

	static AnimNotifyAddMeshMaterialControllerDataGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		materialControllerStateHandleMap = new Dictionary<USkeletalMeshComponent, Dictionary<UAnimNotifyState, MaterialControllerData>>();
	}

	public static void ResetStaticDefaultValue()
	{
		materialControllerStateHandleMap = null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMeshMaterialControllerDataGroup.AnimNotifyAddMeshMaterialControllerDataGroup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyAddMeshMaterialControllerDataGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyAddMeshMaterialControllerDataGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyAddMeshMaterialControllerDataGroup(nint NativeObjectPtr)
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
