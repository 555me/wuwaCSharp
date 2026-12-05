using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCaughtBinding.TsAnimNotifyStateCaughtBinding_C")]
public class TsAnimNotifyStateCaughtBinding : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "FightCameraLogicComponent_CheckCollision_ExecutionAdjust";

	private const string AIRWALL_PORFILENAME = "InvisibleWall";

	private static UTraceSphereElement? _sphereTrace;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCaughtBinding.TsAnimNotifyStateCaughtBinding_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CaughtIds;

	private TArray<string>? _CaughtIds;

	private static int __PropertyOffset_DetectionRadius;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> CaughtIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CaughtIds ?? (_CaughtIds = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtIds, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DetectionRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectionRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectionRadius) = value;
		}
	}

	static TsAnimNotifyStateCaughtBinding()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_sphereTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_sphereTrace = null;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCaughtBinding) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return false;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			return false;
		}
		long? caughtBindingAnsInfo = val.GetComponent<CharacterBuffComponent>()?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotifyState)this).exportIndex);
		CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
		CharacterCaughtNewComponent component2 = val.GetComponent<CharacterCaughtNewComponent>();
		if (component2 != null)
		{
			if (DetectionRadius > 0f)
			{
				CheckPosition(component2);
			}
			component2.SetCaughtBindingAnsInfo(caughtBindingAnsInfo);
			component2.BeginCaught(CaughtIds, (component?.CurrentSkill?.SkillId).GetValueOrDefault());
			return true;
		}
		return false;
	}

	private void CheckPosition(CharacterCaughtNewComponent caughtComponent)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Invalid comparison between Unknown and I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		InitTrace();
		for (int i = 0; i < CaughtIds.Num(); i++)
		{
			string key = CaughtIds.Get(i);
			CharacterActorComponent component = ((EntityComponent)caughtComponent).Entity.GetComponent<CharacterActorComponent>();
			if (component == null || !caughtComponent.PendingCaughtList.TryGetValue(key, out (Entity, long, float) value))
			{
				break;
			}
			Vector actorLocationProxy = component.ActorLocationProxy;
			UTraceSphereElement sphereTrace = _sphereTrace;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)actorLocationProxy);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)actorLocationProxy);
			sphereTrace.Radius = DetectionRadius;
			if (!TraceElementCommon.Instance.SphereTrace(sphereTrace, "FightCameraLogicComponent_CheckCollision_ExecutionAdjust"))
			{
				break;
			}
			bool flag = false;
			UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
			TArray<int> itemArray = hitResult.ItemArray;
			for (int j = 0; j < hitResult.GetHitCount(); j++)
			{
				int num = itemArray.Get(j);
				if (((object)UKuroCollisionLibrary.GetCollisionProfileName(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(hitResult.Components.Get(j)), num)/*cast due to constrained. prefix*/).ToString().Contains("InvisibleWall"))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			CreatureDataComponent component2 = value.Item1.GetComponent<CreatureDataComponent>();
			if (component2 != null && (int)component2.GetEntityType() == 2)
			{
				Vector val = Vector.Create((IVector)(object)component2.GetInitLocation());
				Vector val2 = Vector.Create((IVector)(object)actorLocationProxy);
				Vector val3 = Vector.Create();
				val.Subtraction(val2, val3);
				val3.Normalize(9.99999993922529E-09);
				val3.Multiply((double)DetectionRadius, val3);
				Vector val4 = Vector.Create((IVector)(object)component.ActorLocation).AdditionEqual(val3);
				component.SetActorLocation(val4.ToUeVector(false), "ExecutionAdjustMove", sweep: false);
				CharacterActorComponent component3 = value.Item1.GetComponent<CharacterActorComponent>();
				if (component3 == null)
				{
					break;
				}
				Vector val5 = Vector.Create((IVector)(object)component3.ActorLocation).AdditionEqual(val3);
				component3.SetActorLocation(val5.ToUeVector(false), "ExecutionAdjustMove", sweep: false);
			}
		}
	}

	public static void InitTrace()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		_sphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)_sphereTrace).bIsSingle = false;
		((UTraceBaseElement)_sphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)_sphereTrace).bTraceComplex = false;
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)_sphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		((UTraceBaseElement)_sphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCaughtBinding) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (tsBaseCharacter.CharacterActorComponent == null)
		{
			return false;
		}
		Entity entity = ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity;
		if (entity == null)
		{
			return false;
		}
		CharacterCaughtNewComponent component = entity.GetComponent<CharacterCaughtNewComponent>();
		if (component != null)
		{
			component.EndCaught();
			return true;
		}
		return false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCaughtBinding) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "抓取绑定";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCaughtBinding.TsAnimNotifyStateCaughtBinding_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateCaughtBinding()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateCaughtBinding(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateCaughtBinding(nint NativeObjectPtr)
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
