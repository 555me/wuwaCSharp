using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDetectBox.TsAnimNotifyStateDetectBox_C")]
public class TsAnimNotifyStateDetectBox : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private static Dictionary<int, DetectStateBox> detectStateMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDetectBox.TsAnimNotifyStateDetectBox_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BoxHalfSizeX;

	private static int __PropertyOffset_BoxHalfSizeY;

	private static int __PropertyOffset_BoxHalfSizeZ;

	private static int __PropertyOffset_OffsetX;

	private static int __PropertyOffset_OffsetY;

	private static int __PropertyOffset_OffsetZ;

	private static int __PropertyOffset_ObjectTypes;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _ObjectTypes;

	private static int __PropertyOffset_TagOnHit;

	private static int __PropertyOffset_SendGamePlayEvent;

	private static int __PropertyOffset_DebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BoxHalfSizeX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeX) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BoxHalfSizeY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeY) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BoxHalfSizeZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoxHalfSizeZ) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OffsetX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetX) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OffsetY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetY) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OffsetZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZ) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<TEnumAsByte<EObjectTypeQuery>> ObjectTypes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ObjectTypes ?? (_ObjectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_ObjectTypes, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(ObjectTypes, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag TagOnHit
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagOnHit));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TagOnHit), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool SendGamePlayEvent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SendGamePlayEvent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SendGamePlayEvent) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	static TsAnimNotifyStateDetectBox()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		detectStateMap = new Dictionary<int, DetectStateBox>();
	}

	public static void ResetStaticDefaultValue()
	{
		detectStateMap = null;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDetectBox) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "盒体检测碰撞";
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDetectBox) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (owner is TsBaseCharacter && (owner as TsBaseCharacter).CharacterActorComponent != null)
		{
			int entityIdNoBlueprint = (owner as TsBaseCharacter).GetEntityIdNoBlueprint();
			if (!detectStateMap.TryGetValue(entityIdNoBlueprint, out DetectStateBox value))
			{
				value = new DetectStateBox(new UTraceBoxElement());
				detectStateMap[entityIdNoBlueprint] = value;
			}
			CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
			value.LastFramePosition.FromUeVector(characterActorComponent.ActorLocationProxy);
			((UTraceBaseElement)value.BoxElement).WorldContextObject = (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)owner);
			TArray<TEnumAsByte<EObjectTypeQuery>> objectTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>();
			((UTraceBaseElement)value.BoxElement).SetObjectTypesQuery(ref objectTypes);
			ObjectTypes = objectTypes;
			value.BoxElement.SetBoxHalfSize(BoxHalfSizeX, BoxHalfSizeY, BoxHalfSizeZ);
			if (DebugDraw)
			{
				((UTraceBaseElement)value.BoxElement).SetDrawDebugTrace((EDrawDebugTrace)2);
				((UTraceBaseElement)value.BoxElement).DrawTime = 1f;
			}
			((UTraceBaseElement)value.BoxElement).bIsSingle = true;
			value.Offset.Set((double)OffsetX, (double)OffsetY, (double)OffsetZ);
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDetectBox) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: not null } tsBaseCharacter)
		{
			DetectStateBox valueOrDefault = detectStateMap.GetValueOrDefault(tsBaseCharacter.GetEntityIdNoBlueprint());
			CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			if (valueOrDefault == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Owner", characterActorComponent.Owner);
				buffer[1] = ("蒙太奇路径", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
				instance.Error((ELogModule)285, (ELogAuthor)21, "获取不到状态", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			valueOrDefault.BoxElement.SetBoxOrientation(characterActorComponent.ActorRotationProxy.Pitch, characterActorComponent.ActorRotationProxy.Yaw, characterActorComponent.ActorRotationProxy.Roll);
			((UTraceBaseElement)valueOrDefault.BoxElement).SetStartLocation(valueOrDefault.LastFramePosition.X, valueOrDefault.LastFramePosition.Y, valueOrDefault.LastFramePosition.Z);
			MathUtils.Instance.TransformPosition(characterActorComponent.ActorLocationProxy, characterActorComponent.ActorRotationProxy, characterActorComponent.ActorScaleProxy, valueOrDefault.Offset, valueOrDefault.CurrentPosition);
			((UTraceBaseElement)valueOrDefault.BoxElement).SetEndLocation(valueOrDefault.CurrentPosition.X, valueOrDefault.CurrentPosition.Y, valueOrDefault.CurrentPosition.Z);
			valueOrDefault.LastFramePosition.FromUeVector(valueOrDefault.CurrentPosition);
			if (TraceElementCommon.Instance.BoxTrace(valueOrDefault.BoxElement, "ANS_DetectBox"))
			{
				if (SendGamePlayEvent)
				{
					BaseAbilityComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseAbilityComponent>();
					if (component == null)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("Owner", characterActorComponent.Owner);
						buffer2[1] = ("蒙太奇路径", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
						instance2.Error((ELogModule)285, (ELogAuthor)21, "使用DetectBoxANS的角色没有AbilityComponent", (ReadOnlySpan<(string, object)>)buffer2);
						return false;
					}
					component.SendGameplayEventToActor(TagOnHit);
				}
				else
				{
					BaseTagComponent component2 = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseTagComponent>();
					if (component2 == null)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("Owner", characterActorComponent.Owner);
						buffer3[1] = ("蒙太奇路径", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
						instance3.Error((ELogModule)285, (ELogAuthor)21, "使用DetectBoxANS的角色没有BaseTagComponent", (ReadOnlySpan<(string, object)>)buffer3);
						return false;
					}
					component2.AddTag(GameplayTagExtensions.TagId(TagOnHit));
				}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateDetectBox) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: not null } tsBaseCharacter))
		{
			return true;
		}
		int entityIdNoBlueprint = tsBaseCharacter.GetEntityIdNoBlueprint();
		DetectStateBox valueOrDefault = detectStateMap.GetValueOrDefault(entityIdNoBlueprint);
		CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
		if (valueOrDefault == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", characterActorComponent.Owner);
			buffer[1] = ("蒙太奇路径", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
			instance.Error((ELogModule)285, (ELogAuthor)21, "获取不到状态", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		((UTraceBaseElement)valueOrDefault.BoxElement).Dispose();
		detectStateMap.Remove(entityIdNoBlueprint);
		if (characterActorComponent != null && !SendGamePlayEvent)
		{
			BaseTagComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseTagComponent>();
			if (component == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Owner", characterActorComponent.Owner);
				buffer2[1] = ("蒙太奇路径", UKismetSystemLibrary.GetPathName((UObject)(object)animation));
				instance2.Error((ELogModule)285, (ELogAuthor)21, "使用DetectSphereANS的角色没有BaseTagComponent", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			component.RemoveTag(GameplayTagExtensions.TagId(TagOnHit));
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateDetectBox.TsAnimNotifyStateDetectBox_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateDetectBox()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateDetectBox(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateDetectBox(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
