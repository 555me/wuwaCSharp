using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePositionBranchTarget.TsAnimNotifyStatePositionBranchTarget_C")]
public class TsAnimNotifyStatePositionBranchTarget : TsAnimNotifyStateBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const double INVALID_LAST_LOCATION_THRESHOLD_SQUARED = 4000000.0;

	private bool IsInitialize;

	private UCurveFloat? TsMoveCurve;

	private float TsDistance;

	private float TsMaxDistance;

	private float TsMinDistance;

	private float TsMaxSpeed;

	private bool TsLookAtTarget;

	private bool TsIgnoreZ;

	private bool TsIgnoreHorizontal;

	private bool TsAlwaysMoveZ;

	private bool TsIgnoreRadius;

	private bool TsIsShareTarget;

	private Vector TsTargetOffset = Vector.Create();

	private float TsMinHeightFromTargetFloor;

	private readonly Vector TargetPos = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private Rotator TmpRotator = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private bool TsAllowReverseMovement;

	private bool TsAllowForwardMovement = true;

	private string TsBlackboardKey = "";

	private string TsBlackboardSocket = "";

	private EAnsBranchTargetBlackboardType TsBlackboardType;

	private static List<PositionBranchTargetParams>? _paramPool;

	private static Dictionary<int, PositionBranchTargetParams>? _paramMap;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePositionBranchTarget.TsAnimNotifyStatePositionBranchTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveCurve;

	private static int __PropertyOffset_Distance;

	private static int __PropertyOffset_MaxSpeed;

	private static int __PropertyOffset_是否永远面向目标;

	private static int __PropertyOffset_忽略Z轴方向;

	private static int __PropertyOffset_忽略水平方向;

	private static int __PropertyOffset_永远修正Z轴;

	private static int __PropertyOffset_忽略双方半径;

	private static int __PropertyOffset_IsShareTarget;

	private static int __PropertyOffset_TargetOffset;

	private static int __PropertyOffset_TargetRotation;

	private static int __PropertyOffset_OffsetByOrientation;

	private static int __PropertyOffset_OffsetByAbsolute;

	private static int __PropertyOffset_MinHeightFromTargetFloor;

	private static int __PropertyOffset_允许反向移动;

	private static int __PropertyOffset_允许正向移动;

	private static int __PropertyOffset_黑板类型;

	private static int __PropertyOffset_黑板值;

	private static int __PropertyOffset_黑板目标Socket;

	private static int __PropertyOffset_最小吸附距离;

	private static int __PropertyOffset_最大吸附距离;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? MoveCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveCurve), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Distance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否永远面向目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否永远面向目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否永远面向目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 忽略Z轴方向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略Z轴方向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略Z轴方向) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 忽略水平方向
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略水平方向);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略水平方向) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 永远修正Z轴
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_永远修正Z轴);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_永远修正Z轴) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 忽略双方半径
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略双方半径);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_忽略双方半径) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsShareTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShareTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShareTarget) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector TargetOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator TargetRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetRotation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OffsetByOrientation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetByOrientation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetByOrientation) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OffsetByAbsolute
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetByAbsolute);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetByAbsolute) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinHeightFromTargetFloor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinHeightFromTargetFloor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinHeightFromTargetFloor) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 允许反向移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许反向移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许反向移动) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 允许正向移动
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许正向移动);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许正向移动) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EAnsBranchTargetBlackboardType 黑板类型
	{
		get
		{
			return *(EAnsBranchTargetBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板类型);
		}
		set
		{
			*(EAnsBranchTargetBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string 黑板值
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板值));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板值), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string 黑板目标Socket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板目标Socket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板目标Socket), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 最小吸附距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小吸附距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最小吸附距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 最大吸附距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大吸附距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大吸附距离) = value;
		}
	}

	static TsAnimNotifyStatePositionBranchTarget()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_paramPool = new List<PositionBranchTargetParams>();
		_paramMap = new Dictionary<int, PositionBranchTargetParams>();
	}

	public static void ResetStaticDefaultValue()
	{
		_paramPool = null;
		_paramMap = null;
	}

	private void Initialize()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitialize || GlobalData.IsPlayInEditor)
		{
			IsInitialize = true;
			TsMoveCurve = MoveCurve;
			TsDistance = Distance;
			TsMaxDistance = 最大吸附距离;
			TsMinDistance = 最小吸附距离;
			TsMaxSpeed = MaxSpeed;
			TsLookAtTarget = 是否永远面向目标;
			TsIgnoreZ = 忽略Z轴方向;
			TsIgnoreHorizontal = 忽略水平方向;
			TsAlwaysMoveZ = 永远修正Z轴;
			TsIgnoreRadius = 忽略双方半径;
			TsIsShareTarget = IsShareTarget;
			TsAllowReverseMovement = 允许反向移动;
			TsAllowForwardMovement = 允许正向移动;
			TsBlackboardKey = 黑板值;
			TsBlackboardType = 黑板类型;
			TsBlackboardSocket = 黑板目标Socket;
			TsTargetOffset = Vector.Create((IVector)(object)TargetOffset);
			TmpRotator = Rotator.Create();
			Rotator tmpRotator = TmpRotator;
			FRotator targetRotation = TargetRotation;
			tmpRotator.DeepCopy(ref targetRotation);
			TmpQuat.Reset();
			TmpRotator.Quaternion(TmpQuat);
			TmpQuat.RotateVector(TsTargetOffset, TsTargetOffset);
			TsMinHeightFromTargetFloor = MinHeightFromTargetFloor;
			TargetPos.Reset();
			TmpVector.Reset();
			TmpVector2.Reset();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePositionBranchTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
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

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		Initialize();
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter) && !(owner is TsBaseVehicle))
		{
			return false;
		}
		TsBaseCharacter obj = owner as TsBaseCharacter;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			Entity? entityNoBlueprint = obj.GetEntityNoBlueprint();
			obj2 = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseActorComponent>() : null);
		}
		if (obj2 == null)
		{
			TsBaseVehicle obj3 = owner as TsBaseVehicle;
			if (obj3 == null)
			{
				obj2 = null;
			}
			else
			{
				Entity? entityNoBlueprint2 = obj3.GetEntityNoBlueprint();
				obj2 = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<BaseActorComponent>() : null);
			}
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj2;
		if (baseActorComponent == null)
		{
			return false;
		}
		BaseSkillComponent component = ((EntityComponent)baseActorComponent).Entity.GetComponent<BaseSkillComponent>();
		BaseSkillComponent baseSkillComponent = null;
		if (TsIsShareTarget)
		{
			CreatureDataComponent component2 = ((EntityComponent)baseActorComponent).Entity.GetComponent<CreatureDataComponent>();
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(component2.GetSummonerId())?.Entity;
			baseSkillComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseSkillComponent>() : null);
			if (baseSkillComponent == null)
			{
				baseSkillComponent = component;
			}
		}
		else
		{
			baseSkillComponent = component;
		}
		if (baseSkillComponent == null)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)6, "No SkillComponent", new ReadOnlySpan<(string, object)>(("Actor", (object)baseActorComponent.Owner)));
			return false;
		}
		if (_paramPool == null || _paramMap == null)
		{
			return false;
		}
		if (!_paramMap.TryGetValue(((ObjectBase)((EntityComponent)baseActorComponent).Entity).Id, out PositionBranchTargetParams value) || value == null)
		{
			if (_paramPool.Count > 0)
			{
				value = _paramPool[_paramPool.Count - 1];
				_paramPool.RemoveAt(_paramPool.Count - 1);
			}
			else
			{
				value = new PositionBranchTargetParams();
			}
		}
		value.BaseActorComp = baseActorComponent;
		value.BaseUnifiedComp = ((EntityComponent)baseActorComponent).Entity.GetComponent<BaseUnifiedStateComponent>();
		value.BaseSkillComp = baseSkillComponent;
		value.NowTime = 0f;
		value.TotalTime = totalDuration;
		if (!value.RefreshTarget(TsBlackboardKey, TsBlackboardType, TsBlackboardSocket))
		{
			return true;
		}
		int key = ((owner is TsBaseCharacter tsBaseCharacter) ? tsBaseCharacter.GetEntityIdNoBlueprint() : (owner as TsBaseVehicle).GetEntityIdNoBlueprint());
		_paramMap[key] = value;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePositionBranchTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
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

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float frameDeltaTime)
	{
		if ((double)frameDeltaTime < 0.0001)
		{
			return false;
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		TsBaseCharacter tsBaseCharacter = owner as TsBaseCharacter;
		TsBaseVehicle tsBaseVehicle = owner as TsBaseVehicle;
		if (tsBaseCharacter == null && tsBaseVehicle == null)
		{
			return false;
		}
		int key = tsBaseCharacter?.GetEntityIdNoBlueprint() ?? tsBaseVehicle.GetEntityIdNoBlueprint();
		if (_paramMap == null)
		{
			return false;
		}
		if (!_paramMap.TryGetValue(key, out PositionBranchTargetParams value) || value == null)
		{
			return false;
		}
		if (value.RefreshTarget(TsBlackboardKey, TsBlackboardType, TsBlackboardSocket))
		{
			MoveToTarget(frameDeltaTime, value);
			value.LastLocation.DeepCopy(value.BaseActorComp.ActorLocationProxy);
		}
		value.NowTime += frameDeltaTime;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePositionBranchTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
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

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
		if (_paramPool == null || _paramMap == null)
		{
			return false;
		}
		if (!_paramMap.TryGetValue(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id, out PositionBranchTargetParams value) || value == null)
		{
			return false;
		}
		_paramMap.Remove(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
		value.Clear();
		_paramPool.Add(value);
		return true;
	}

	private void GetTargetPos(PositionBranchTargetParams @params, Vector outVector)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (@params.TargetPos != null)
		{
			outVector.DeepCopy(@params.TargetPos);
			if (OffsetByAbsolute)
			{
				TmpVector.DeepCopy(TsTargetOffset);
			}
			else
			{
				if (OffsetByOrientation)
				{
					outVector.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector);
				}
				else
				{
					@params.BaseActorComp.ActorLocationProxy.Subtraction(outVector, TmpVector);
				}
				TmpVector.ToOrientationQuat((IQuat)(object)TmpQuat);
				TmpQuat.RotateVector(TsTargetOffset, TmpVector);
			}
			outVector.AdditionEqual(TmpVector);
			return;
		}
		if (!string.IsNullOrEmpty(@params.SocketName))
		{
			if (@params.TargetCharActorComp?.Actor != null)
			{
				FName val = FNameUtil.GetDynamicFName(@params.SocketName) ?? FName.NAME_None;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)@params.TargetCharActorComp.Actor).Mesh).D_GetSocketLocation(val);
				outVector.FromUeVector(ref val2);
			}
			else
			{
				outVector.DeepCopy(@params.TargetBaseActorComp.ActorLocationProxy);
			}
		}
		else
		{
			outVector.DeepCopy(@params.TargetBaseActorComp.ActorLocationProxy);
		}
		if (OffsetByAbsolute)
		{
			TmpVector.DeepCopy(TsTargetOffset);
		}
		else if (OffsetByOrientation)
		{
			outVector.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector);
			TmpVector.ToOrientationQuat((IQuat)(object)TmpQuat);
			TmpQuat.RotateVector(TsTargetOffset, TmpVector);
		}
		else
		{
			@params.TargetBaseActorComp.ActorQuatProxy.RotateVector(TsTargetOffset, TmpVector);
		}
		outVector.AdditionEqual(TmpVector);
		if (@params.TargetCharActorComp != null)
		{
			double num = GravityUtils.Instance.GetZnInGravityForActor(@params.TargetBaseActorComp, @params.TargetCharActorComp.FloorLocation) + (double)TsMinHeightFromTargetFloor;
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(@params.TargetBaseActorComp, outVector);
			if (num > znInGravityForActor)
			{
				GravityUtils.Instance.AddZnInGravityForActor(@params.TargetBaseActorComp, outVector, num - znInGravityForActor);
			}
		}
	}

	private double GetTowardVector(PositionBranchTargetParams @params, Vector outVector)
	{
		GetTargetPos(@params, TargetPos);
		TargetPos.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector);
		TargetPos.Subtraction(@params.LastLocation, TmpVector2);
		double num = TmpVector.DotProduct(TmpVector2);
		outVector.DeepCopy(TmpVector);
		if (TsIgnoreZ)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(@params.BaseActorComp, outVector);
			if (!(num < 0.0))
			{
				return outVector.Size();
			}
			return -1.0;
		}
		if (TsIgnoreHorizontal)
		{
			GravityUtils.Instance.ConvertToVerticalVectorForActor(@params.BaseActorComp, outVector);
			if (!(num < 0.0))
			{
				return outVector.Size();
			}
			return -1.0;
		}
		if (!(num < 0.0))
		{
			return Math.Sqrt(GravityUtils.Instance.GetPlanarSizeSquared2dForActor(@params.BaseActorComp, outVector));
		}
		return -1.0;
	}

	private double GetRate(float delta, PositionBranchTargetParams @params)
	{
		double num = 1.0;
		float num2 = @params.NowTime + delta;
		if (@params.TotalTime <= num2)
		{
			return 1.0;
		}
		if (TsMoveCurve != null)
		{
			float floatValue = TsMoveCurve.GetFloatValue(@params.NowTime / @params.TotalTime);
			float floatValue2 = TsMoveCurve.GetFloatValue(num2 / @params.TotalTime);
			if (floatValue >= 1f)
			{
				return 0.0;
			}
			return (floatValue2 - floatValue) / (1f - floatValue);
		}
		double cubicValue = MathUtils.Instance.GetCubicValue((double)(@params.NowTime / @params.TotalTime));
		double cubicValue2 = MathUtils.Instance.GetCubicValue((double)(num2 / @params.TotalTime));
		if (cubicValue >= 1.0)
		{
			return 0.0;
		}
		return (cubicValue2 - cubicValue) / (1.0 - cubicValue);
	}

	private void MoveToTarget(float delta, PositionBranchTargetParams @params)
	{
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		double towardVector = GetTowardVector(@params, TmpVector);
		if ((TsMinDistance > 0f && towardVector < (double)TsMinDistance) || (TsMaxDistance > 0f && towardVector > (double)TsMaxDistance))
		{
			return;
		}
		double num = TsDistance;
		if (!TsIgnoreRadius)
		{
			num += (double)@params.BaseActorComp.ScaledRadius;
			if (@params.TargetCharActorComp != null && string.IsNullOrEmpty(@params.SocketName))
			{
				num += (double)@params.TargetCharActorComp.ScaledRadius;
			}
		}
		if (towardVector > 0.0001 && ((num < towardVector && TsAllowForwardMovement) || (num > towardVector && TsAllowReverseMovement)))
		{
			if (TsMaxSpeed <= 0f)
			{
				return;
			}
			double rate = GetRate(delta, @params);
			if (rate <= 0.0)
			{
				return;
			}
			double num2 = TmpVector.Size();
			double num3 = MathUtils.Instance.Clamp((num2 - num) * rate, (double)((0f - TsMaxSpeed) * delta), (double)(TsMaxSpeed * delta));
			TmpVector.MultiplyEqual(num3 / num2);
		}
		else
		{
			@params.LastLocation.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector);
			if (TsAlwaysMoveZ && !TsIgnoreZ)
			{
				double rate2 = GetRate(delta, @params);
				TargetPos.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector2);
				double newZ = MathUtils.Instance.Clamp(GravityUtils.Instance.GetZnInGravityForActor(@params.BaseActorComp, TmpVector2) * rate2, (double)((0f - TsMaxSpeed) * delta), (double)(TsMaxSpeed * delta));
				GravityUtils.Instance.SetZnInGravityForActor(@params.BaseActorComp, TmpVector, newZ);
			}
			else
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(@params.BaseActorComp, TmpVector);
			}
			if (TmpVector.SizeSquared() > 4000000.0)
			{
				TmpVector.Reset();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Actor", @params.BaseActorComp?.Owner);
				buffer[1] = ("Last", @params.LastLocation);
				buffer[2] = ("ActorLast", @params.BaseActorComp?.LastActorLocation);
				buffer[3] = ("Now", @params.BaseActorComp?.ActorLocationProxy);
				instance.Warn((ELogModule)83, (ELogAuthor)6, "LastLocation太远，很危险，无视掉", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		BaseMoveComponent baseMoveComponent = @params.BaseActorComp?.MoveComp;
		if (baseMoveComponent != null)
		{
			baseMoveComponent.MoveCharacter(TmpVector, delta, "TsAnimNotifyStatePositionBranchTarget");
			if (TsLookAtTarget)
			{
				TargetPos.Subtraction(@params.BaseActorComp.ActorLocationProxy, TmpVector);
				Vector gravityUp = baseMoveComponent.GravityUp;
				MathUtils.Instance.LookRotationUpFirst(TmpVector, gravityUp, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				@params.BaseActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsAnimNotifyStatePositionBranchTarget", sweep: false);
			}
		}
		else
		{
			TmpVector.AdditionEqual(@params.BaseActorComp.ActorLocationProxy);
			if (TsLookAtTarget)
			{
				Vector val = @params.BaseActorComp?.VehicleMoveComp?.GravityUp ?? Vector.UpVectorProxy;
				MathUtils.Instance.LookRotationUpFirst(TmpVector, val, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				@params.BaseActorComp?.SetActorLocationAndRotation(TmpVector.ToUeVector(false), TmpRotator.ToUeRotator(), "TsAnimNotifyStatePositionBranchTarget", sweep: true);
			}
			else
			{
				@params.BaseActorComp?.SetActorLocation(TmpVector.ToUeVector(false), "TsAnimNotifyStatePositionBranchTarget");
			}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStatePositionBranchTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "位移吸附到目标位置";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStatePositionBranchTarget.TsAnimNotifyStatePositionBranchTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStatePositionBranchTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStatePositionBranchTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStatePositionBranchTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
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

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
