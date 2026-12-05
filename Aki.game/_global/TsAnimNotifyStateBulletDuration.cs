using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Tools;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBulletDuration.TsAnimNotifyStateBulletDuration_C")]
public class TsAnimNotifyStateBulletDuration : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	public Dictionary<USkeletalMeshComponent, int[]> BulletEntityIdsMap;

	private Nullable UeTransform;

	private AActor[]? ArrayPreviewActor;

	private AActor? PreviewActor;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBulletDuration.TsAnimNotifyStateBulletDuration_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BulletIds;

	private TArray<string>? _BulletIds;

	private static int __PropertyOffset_LocationOffsets;

	private TArray<FVector>? _LocationOffsets;

	private static int __PropertyOffset_RotatorOffsets;

	private TArray<FRotator>? _RotatorOffsets;

	private static int __PropertyOffset_DestroyEffectImmediately;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> BulletIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletIds ?? (_BulletIds = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletIds, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(BulletIds, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FVector> LocationOffsets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LocationOffsets ?? (_LocationOffsets = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffsets, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(LocationOffsets, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FRotator> RotatorOffsets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RotatorOffsets ?? (_RotatorOffsets = new TArray<FRotator>(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorOffsets, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FRotator>(RotatorOffsets, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DestroyEffectImmediately
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyEffectImmediately);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DestroyEffectImmediately) = value;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateBulletDuration) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Invalid comparison between Unknown and I4
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		Initialize();
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner is TsBaseCharacter || owner is TsBaseVehicle)
		{
			Entity entityNoBlueprint = (owner as TsBaseCharacter).GetEntityNoBlueprint();
			if (entityNoBlueprint != null && ((ObjectBase)entityNoBlueprint).Valid)
			{
				long? preContextId = entityNoBlueprint.GetComponent<BaseBuffComponent>()?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
				int skillId = entityNoBlueprint.GetComponent<BaseSkillComponent>()?.GetCurrentMontageCorrespondingSkillId() ?? 0;
				int num = BulletIds.Num();
				int num2 = LocationOffsets.Num();
				List<int> list = new List<int>();
				for (int i = 0; i < num; i++)
				{
					Nullable locationOffset = null;
					if (num2 > i)
					{
						locationOffset = LocationOffsets.Get(i);
					}
					Nullable beginRotatorOffset = null;
					if (num2 > i)
					{
						beginRotatorOffset = RotatorOffsets.Get(i);
					}
					list.Add(BulletUtil.CreateBulletFromAN(owner as TsBaseCharacter, BulletIds.Get(i), UeTransform.Value, skillId, needSync: false, preContextId, null, locationOffset, beginRotatorOffset));
				}
				BulletEntityIdsMap.Add(meshComp, list.ToArray());
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Name", owner);
				buffer[1] = ("location", owner.D_K2_GetActorLocation());
				instance.Warn((ELogModule)72, (ELogAuthor)58, "No Entity for TsBaseCharacter", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		TArray<string> bulletIdArray = BulletIds;
		int num3 = bulletIdArray.Num();
		if (num3 <= 0)
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)owner));
		if ((int)worldType != 2 && (int)worldType != 4)
		{
			return false;
		}
		ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)8), (Action)(() =>
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			string pathName = UKismetSystemLibrary.GetPathName(UKismetSystemLibrary.GetOuterObject((UObject)(object)this));
			ArrayPreviewActor = new AActor[num3];
			for (int j = 0; j < num3; j++)
			{
				AActor Ret = new AActor();
				BPL_BulletPreview_C.ShowBulletPreview(pathName, new FName(bulletIdArray.Get(j)), owner, meshComp, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)owner), ref Ret);
				PreviewActor = Ret;
				ArrayPreviewActor[j] = PreviewActor;
				PreviewActor = null;
			}
		}), "js_undefined");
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateBulletDuration) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner is TsBaseCharacter || owner is TsBaseVehicle)
		{
			Entity? entityNoBlueprint = (owner as TsBaseCharacter).GetEntityNoBlueprint();
			if (entityNoBlueprint != null && ((ObjectBase)entityNoBlueprint).Valid)
			{
				int[] array = (BulletEntityIdsMap.TryGetValue(meshComp, out int[] value) ? value : new int[0]);
				foreach (int id in array)
				{
					BulletController.Instance.DestroyBullet(id, summonChild: false, EBulletDestroyReason.Normal, DestroyEffectImmediately);
				}
				BulletEntityIdsMap.Remove(meshComp);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Name", owner);
				buffer[1] = ("location", owner.D_K2_GetActorLocation());
				instance.Warn((ELogModule)84, (ELogAuthor)6, "No Entity for TsBaseCharacter", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (ArrayPreviewActor == null)
		{
			return false;
		}
		AActor[] arrayPreviewActor = ArrayPreviewActor;
		for (int i = 0; i < arrayPreviewActor.Length; i++)
		{
			arrayPreviewActor[i].K2_DestroyActor();
		}
		ArrayPreviewActor = null;
		return false;
	}

	private void Initialize()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (BulletEntityIdsMap == null)
		{
			BulletEntityIdsMap = new Dictionary<USkeletalMeshComponent, int[]>();
		}
		if (!UeTransform.HasValue)
		{
			UeTransform = new FTransformDouble();
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateBulletDuration) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "创建子弹";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBulletDuration.TsAnimNotifyStateBulletDuration_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateBulletDuration()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateBulletDuration(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateBulletDuration(nint NativeObjectPtr)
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
