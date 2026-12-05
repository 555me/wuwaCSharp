using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAirAttack.TsAnimNotifyAirAttack_C")]
public class TsAnimNotifyAirAttack : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	private readonly Vector TempVector1 = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAirAttack.TsAnimNotifyAirAttack_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Speed;

	private static int __PropertyOffset_Offset;

	private static int __PropertyOffset_MaxDistance;

	private static int __PropertyOffset_MinTan;

	private static int __PropertyOffset_MaxTan;

	private static int __PropertyOffset_MaxTime;

	private static int __PropertyOffset_DrawDebug;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Speed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Speed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Offset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinTan
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTan);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTan) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxTan
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTan);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTan) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DrawDebug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawDebug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawDebug) = value;
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyAirAttack) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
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
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
		BaseMoveComponent baseMoveComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseMoveComponent>() : null);
		BaseAbilityComponent baseAbilityComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseAbilityComponent>() : null);
		if (characterActorComponent == null || baseMoveComponent == null || baseAbilityComponent == null)
		{
			return false;
		}
		if (Speed <= 0f)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)characterActorComponent).Entity, "下落攻击速度配置必须大于0", ("速度", (object)Speed));
			return false;
		}
		if (MaxDistance < 0f)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)characterActorComponent).Entity, "下落攻击最大距离配置必须大于0", ("最大距离", (object)MaxDistance));
			return false;
		}
		EntityHandle entityHandle = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseSkillComponent>()?.SkillTarget;
		if (entityHandle == null || !entityHandle.Valid)
		{
			SetVerticalSpeed(baseMoveComponent, baseAbilityComponent);
			return true;
		}
		BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
		Vector actorLocationProxy = component.ActorLocationProxy;
		if (component is CharacterActorComponent characterActorComponent2)
		{
			baseMoveComponent.GravityUp.Multiply((double)characterActorComponent2.ScaledHalfHeight, TempVector1);
			actorLocationProxy.Subtraction(TempVector1, TempVector1);
		}
		else
		{
			TempVector1.DeepCopy(actorLocationProxy);
		}
		Vector actorLocationProxy2 = characterActorComponent.ActorLocationProxy;
		baseMoveComponent.GravityUp.Multiply((double)characterActorComponent.ScaledHalfHeight, TempVector2);
		actorLocationProxy2.Subtraction(TempVector2, TempVector2);
		double distSquared2dForActor = GravityUtils.Instance.GetDistSquared2dForActor(characterActorComponent, TempVector1, TempVector2);
		TempVector1.SubtractionEqual(TempVector2);
		double num = Math.Sqrt(TempVector1.SizeSquared() - distSquared2dForActor);
		double num2 = Math.Sqrt(distSquared2dForActor);
		num2 -= (double)Offset;
		num2 = MathUtils.Instance.Clamp(num2, 0.0, (double)MaxDistance);
		double num3 = Math.Atan2(num2, num);
		float num4 = MathUtils.Instance.Clamp(MinTan, 0f, 90f) * ((float)Math.PI / 180f);
		float num5 = MathUtils.Instance.Clamp(MaxTan, 0f, 90f) * ((float)Math.PI / 180f);
		num3 = MathUtils.Instance.Clamp(num3, (double)num4, (double)num5);
		Vector actorForwardProxy = characterActorComponent.ActorForwardProxy;
		double num6 = num * Math.Tan(num3);
		actorForwardProxy.Multiply(num6, TempVector1);
		baseMoveComponent.GravityDirect.Multiply(num, TempVector3);
		TempVector3.AdditionEqual(TempVector1);
		TempVector3.AdditionEqual(TempVector2);
		Draw(TempVector2, TempVector3);
		double num7 = (double)Speed * Math.Tan(num3);
		actorForwardProxy.Multiply(num7, TempVector1);
		float speed = Speed;
		baseMoveComponent.GravityDirect.Multiply((double)speed, TempVector3);
		TempVector3.Addition(TempVector1, TempVector1);
		TempVector1.Multiply((double)MaxTime, TempVector3);
		TempVector2.Addition(TempVector3, TempVector3);
		if (!IsHit(TempVector2, TempVector3))
		{
			SetVerticalSpeed(baseMoveComponent, baseAbilityComponent);
			return true;
		}
		SetSlopeSpeed(baseMoveComponent, baseAbilityComponent, num3, num6, num, TempVector1);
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
		if (((object)this).GetType() == typeof(TsAnimNotifyAirAttack) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "空中攻击位移";
	}

	private void Draw(Vector start, Vector end)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (DrawDebug)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, start.ToUeVector(false), end.ToUeVector(false), 15f, new FLinearColor(1f, 0f, 0f, 1f), 5f, 5f);
		}
	}

	private bool IsHit(Vector start, Vector end)
	{
		UTraceLineElement staticLineTrace = SkillUtils.GetStaticLineTrace();
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)end);
		if (TraceElementCommon.Instance.LineTrace(staticLineTrace, "TsAnimNotifyAirAttack.IsHit"))
		{
			return ((UTraceBaseElement)staticLineTrace).HitResult.bBlockingHit;
		}
		return false;
	}

	private void SetVerticalSpeed(BaseMoveComponent moveComp, BaseAbilityComponent abilityComp)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		moveComp.GravityDirect.Multiply((double)Speed, TempVector1);
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)moveComp).Entity, "空中攻击（垂直）", ("速度", (object)TempVector1));
		moveComp.SetForceSpeed((IVector)(object)TempVector1);
		abilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.垂直下落攻击"]).Value);
	}

	private void SetSlopeSpeed(BaseMoveComponent moveComp, BaseAbilityComponent abilityComp, double angle, double dist2dFinal, double deltaHeight, Vector speed)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)moveComp).Entity;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("夹角", angle * 57.295780181884766);
		buffer[1] = ("水平距离", dist2dFinal);
		buffer[2] = ("高度差", deltaHeight);
		buffer[3] = ("速度向量", speed);
		instance.Info(CombatLog.EDebugModule.Skill, entity, "空中攻击（斜向）", buffer);
		moveComp.SetForceSpeed((IVector)(object)speed);
		abilityComp.SendGameplayEventToActor(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["角色.Common.下落攻击状态.斜向下落攻击"]).Value);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyAirAttack.TsAnimNotifyAirAttack_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyAirAttack()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyAirAttack(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyAirAttack(nint NativeObjectPtr)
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
