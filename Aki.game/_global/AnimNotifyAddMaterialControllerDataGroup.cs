using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMaterialControllerDataGroup.AnimNotifyAddMaterialControllerDataGroup_C")]
public class AnimNotifyAddMaterialControllerDataGroup : UKuroAnimNotify, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMaterialControllerDataGroup.AnimNotifyAddMaterialControllerDataGroup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaterialAssetData;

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

	public bool IsAllValid(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		PD_CharacterControllerDataGroup_C? materialAssetData = MaterialAssetData;
		if (materialAssetData == null || !((UnrealObject)materialAssetData).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer[1] = ("动画", animation);
			instance.Error((ELogModule)75, (ELogAuthor)13, "错误：特效DA不合法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (meshComp == null || !((UnrealObject)meshComp).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
			buffer2[1] = ("动画", animation);
			instance2.Error((ELogModule)75, (ELogAuthor)13, "错误：动画Mesh不合法", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Actor", ((UActorComponent)meshComp).GetOwner());
			buffer3[1] = ("动画", animation);
			instance3.Error((ELogModule)75, (ELogAuthor)13, "错误：动画Owner不合法", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		for (int i = 0; i < MaterialAssetData.DataMap.Num(); i++)
		{
			PD_CharacterControllerData_C key = MaterialAssetData.DataMap.GetKey(i);
			if (key != null && key.DataType != TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Timeline))
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
				buffer4[0] = ("Actor", (meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
				buffer4[1] = ("动画", animation);
				buffer4[2] = ("DAGroup", MaterialAssetData);
				instance4.Error((ELogModule)75, (ELogAuthor)13, "错误：DAGroup的每一个子项不能是Runtime类型,Runtime类型请使用AnimNotifyStateAddMaterialControllerDataGroup", (ReadOnlySpan<(string, object)>)buffer4);
				return false;
			}
		}
		return true;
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
		if (((object)this).GetType() == typeof(AnimNotifyAddMaterialControllerDataGroup) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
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
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAllValid(meshComp, animation))
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner is TsBaseCharacter tsBaseCharacter)
		{
			if (!tsBaseCharacter.CharRenderingComponent.CheckInit())
			{
				tsBaseCharacter.CharRenderingComponent.Init(tsBaseCharacter.RenderType);
			}
			return tsBaseCharacter.CharRenderingComponent.AddMaterialControllerDataGroupWithAnimObject((UObject?)(object)MaterialAssetData, meshComp) >= 0f;
		}
		CharRenderingComponent charRenderingComponent = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
		if (charRenderingComponent == null)
		{
			charRenderingComponent = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
			charRenderingComponent.Init(ECharacterRenderingType.Effect);
			charRenderingComponent.SetLogicOwner(owner);
		}
		return charRenderingComponent.AddMaterialControllerDataGroupWithAnimObject((UObject?)(object)MaterialAssetData, meshComp) >= 0f;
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
		if (((object)this).GetType() == typeof(AnimNotifyAddMaterialControllerDataGroup) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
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
			return "材质控制器组:" + UBlueprintPathsLibrary.GetBaseFilename(text, true);
		}
		return "材质控制器组";
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Character/AnimNotify/AnimNotifyAddMaterialControllerDataGroup.AnimNotifyAddMaterialControllerDataGroup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public AnimNotifyAddMaterialControllerDataGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public AnimNotifyAddMaterialControllerDataGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected AnimNotifyAddMaterialControllerDataGroup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
