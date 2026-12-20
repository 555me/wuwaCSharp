using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Common;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyStateAddMaterialControllerData.AnimNotifyStateAddMaterialControllerData_C")]
public class AnimNotifyStateAddMaterialControllerData : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private class MaterialControllerData
	{
		public int HandleId = -1;

		public CharRenderingComponent? CharRenderingComponent;
	}

	private static Dictionary<USkeletalMeshComponent, Dictionary<UAnimNotifyState, MaterialControllerData>> MaterialControllerStateHandleMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyStateAddMaterialControllerData.AnimNotifyStateAddMaterialControllerData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaterialAssetData;

	private static int __PropertyOffset_NeedAnyTag;

	private static int __PropertyOffset_PlayNeedTags;

	private TMap<FGameplayTag, bool>? _PlayNeedTags;

	private static int __PropertyOffset_TagCheckWithOwner;

	private static int __PropertyOffset_OnlyAddOnTsBaseCharacter;

	private static int __PropertyOffset_OnlyAddOnUiActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PD_CharacterControllerData_C? MaterialAssetData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialAssetData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MaterialAssetData), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NeedAnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedAnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NeedAnyTag) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<FGameplayTag, bool> PlayNeedTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PlayNeedTags ?? (_PlayNeedTags = new TMap<FGameplayTag, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_PlayNeedTags, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, bool>(PlayNeedTags, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool TagCheckWithOwner
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagCheckWithOwner);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagCheckWithOwner) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OnlyAddOnTsBaseCharacter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyAddOnTsBaseCharacter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyAddOnTsBaseCharacter) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OnlyAddOnUiActor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyAddOnUiActor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnlyAddOnUiActor) = value;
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
		if (((object)this).GetType() == typeof(AnimNotifyStateAddMaterialControllerData) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		if (!IsAllValid(meshComp, animation))
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		if (OnlyAddOnTsBaseCharacter && !(owner is TsBaseCharacter))
		{
			return false;
		}
		bool flag = OnlyAddOnUiActor;
		if (flag)
		{
			bool flag2 = ((owner is TsUiSceneRoleActor || owner is TsSkeletalObserver) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		if (!Info.Instance.IsInCg() && !GameplayTagsCheck(owner))
		{
			return false;
		}
		flag = ((owner is TsUiSceneRoleActor || owner is TsSkeletalObserver) ? true : false);
		if (flag && !UiModelTagsCheck(owner))
		{
			return false;
		}
		CharRenderingComponent charRenderingComponent = null;
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			charRenderingComponent = tsBaseCharacter.CharRenderingComponent;
			if (!charRenderingComponent.CheckInit())
			{
				charRenderingComponent.Init(tsBaseCharacter.RenderType);
			}
			string text = tsBaseCharacter.CharacterActorComponent?.GetReplaceEffect(UKismetSystemLibrary.GetPathName((UObject)(object)MaterialAssetData));
			PD_CharacterControllerData_C data = ((!string.IsNullOrEmpty(text)) ? ResourceSystem.Instance.Load<PD_CharacterControllerData_C>(text, "js_undefined") : MaterialAssetData);
			num = (int)charRenderingComponent.AddMaterialControllerDataWithAnimObject((UObject?)(object)data, meshComp);
		}
		else if (owner is TsBaseVehicle tsBaseVehicle)
		{
			charRenderingComponent = tsBaseVehicle.CharRenderingComponent;
			if (!charRenderingComponent.CheckInit())
			{
				charRenderingComponent.Init(tsBaseVehicle.RenderType);
			}
			Entity? entityNoBlueprint = tsBaseVehicle.GetEntityNoBlueprint();
			string text2 = ((entityNoBlueprint == null) ? null : entityNoBlueprint.GetComponent<BaseActorComponent>()?.GetReplaceEffect(UKismetSystemLibrary.GetPathName((UObject)(object)MaterialAssetData)));
			PD_CharacterControllerData_C data2 = ((!string.IsNullOrEmpty(text2)) ? ResourceSystem.Instance.Load<PD_CharacterControllerData_C>(text2, "js_undefined") : MaterialAssetData);
			num = (int)charRenderingComponent.AddMaterialControllerDataWithAnimObject((UObject?)(object)data2, meshComp);
		}
		else if (owner is TsUiSceneRoleActor tsUiSceneRoleActor)
		{
			num = tsUiSceneRoleActor.Model.CheckGetComponent<UiModelRenderingMaterialComponent>().AddRenderingMaterialWithAnimObject(MaterialAssetData, meshComp);
		}
		else
		{
			charRenderingComponent = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
			if (charRenderingComponent == null)
			{
				charRenderingComponent = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
				charRenderingComponent.Init(ECharacterRenderingType.Effect);
				charRenderingComponent.SetLogicOwner(owner);
			}
			num = (int)charRenderingComponent.AddMaterialControllerDataWithAnimObject((UObject?)(object)MaterialAssetData, meshComp);
		}
		if (num >= 0)
		{
			if (!MaterialControllerStateHandleMap.TryGetValue(meshComp, out Dictionary<UAnimNotifyState, MaterialControllerData> value))
			{
				value = new Dictionary<UAnimNotifyState, MaterialControllerData>();
				MaterialControllerStateHandleMap[meshComp] = value;
			}
			MaterialControllerData value2 = new MaterialControllerData
			{
				HandleId = num,
				CharRenderingComponent = charRenderingComponent
			};
			value[(UAnimNotifyState)(object)this] = value2;
			return true;
		}
		return false;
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
		if (((object)this).GetType() == typeof(AnimNotifyStateAddMaterialControllerData) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (meshComp == null)
		{
			return true;
		}
		if (!MaterialControllerStateHandleMap.TryGetValue(meshComp, out Dictionary<UAnimNotifyState, MaterialControllerData> value))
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
			MaterialControllerStateHandleMap.Remove(meshComp);
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null)
		{
			return false;
		}
		try
		{
			if (owner is TsUiSceneRoleActor tsUiSceneRoleActor)
			{
				tsUiSceneRoleActor.Model.CheckGetComponent<UiModelRenderingMaterialComponent>().RemoveRenderingMaterialWithEnding(value2.HandleId);
				return true;
			}
			value2.CharRenderingComponent?.RemoveMaterialControllerDataWithEnding(value2.HandleId);
			return true;
		}
		catch
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer[1] = ("动画", animation);
			buffer[2] = ("handleId", value2.HandleId);
			instance.Warn((ELogModule)77, (ELogAuthor)26, "AnimNotifyStateAddMaterialControllerData移除材质控制器特效失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return false;
	}

	public bool IsAllValid(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		PD_CharacterControllerData_C? materialAssetData = MaterialAssetData;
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
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Actor", ((UActorComponent)meshComp).GetOwner());
			buffer3[1] = ("动画", animation);
			instance3.Error((ELogModule)77, (ELogAuthor)13, "错误：动画Owner不合法", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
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
		if (((object)this).GetType() == typeof(AnimNotifyStateAddMaterialControllerData) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		PD_CharacterControllerData_C? materialAssetData = MaterialAssetData;
		string text = ((materialAssetData != null) ? ((UnrealUObject)materialAssetData).GetName() : null);
		if (!string.IsNullOrEmpty(text))
		{
			return "材质控制器:" + UBlueprintPathsLibrary.GetBaseFilename(text, true);
		}
		return "材质控制器";
	}

	private bool UiModelTagsCheck(AActor outer)
	{
		List<UiModelTagComponent> selfAndOwnerComponents = UiModelUtil.Instance.GetSelfAndOwnerComponents<UiModelTagComponent>(outer, TagCheckWithOwner);
		if (selfAndOwnerComponents == null || selfAndOwnerComponents.Count == 0)
		{
			return true;
		}
		foreach (UiModelTagComponent item in selfAndOwnerComponents)
		{
			if (TsAnimNotifyUtils.CheckTags(NeedAnyTag, PlayNeedTags, item.ContainsTagById))
			{
				return true;
			}
		}
		return false;
	}

	private bool GameplayTagsCheck(AActor outer)
	{
		BaseTagComponent baseTagComponent = null;
		if (outer is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
		{
			object obj;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
			}
			baseTagComponent = (BaseTagComponent)obj;
		}
		else if (TagCheckWithOwner)
		{
			int num = 0;
			if (outer is TsEffectActor tsEffectActor)
			{
				num = tsEffectActor.OwnerEntityId;
			}
			else
			{
				AEffectSystemActor val = (AEffectSystemActor)(object)((outer is AEffectSystemActor) ? outer : null);
				if (val != null)
				{
					num = val.GetOwnerEntityId();
				}
			}
			if (num != 0)
			{
				EntityHandle? entityById = CreatureModel.Instance.GetEntityById(num);
				object obj2;
				if (entityById == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = entityById.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseTagComponent>() : null);
				}
				baseTagComponent = (BaseTagComponent)obj2;
			}
		}
		if (baseTagComponent == null)
		{
			return true;
		}
		return TsAnimNotifyUtils.CheckTags(NeedAnyTag, PlayNeedTags, baseTagComponent.HasTag);
	}

	static AnimNotifyStateAddMaterialControllerData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MaterialControllerStateHandleMap = new Dictionary<USkeletalMeshComponent, Dictionary<UAnimNotifyState, MaterialControllerData>>();
	}

	public static void ResetStaticDefaultValue()
	{
		MaterialControllerStateHandleMap = null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyStateAddMaterialControllerData.AnimNotifyStateAddMaterialControllerData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyStateAddMaterialControllerData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyStateAddMaterialControllerData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyStateAddMaterialControllerData(nint NativeObjectPtr)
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
