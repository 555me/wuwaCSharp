using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Battle;
using CSharpScript.Game.Manager;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Battle/WuYinQuBattleActor.WuYinQuBattleActor_C")]
public class WuYinQuBattleActor : AKuroWuYinQuActorBase, IUnrealUObject, IUnrealObject
{
	private EWuYinQuState CurrentBattleState = EWuYinQuState.Nothing;

	private EWuYinQuState LastBattleState = EWuYinQuState.Nothing;

	private bool IsInit;

	private StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>? StateMachine;

	private PostProcessTrigger? IdleInnerPostProcessTrigger;

	private PostProcessTrigger? IdleOuterPostProcessTrigger;

	private PostProcessTrigger? FightingPhase1PostProcessTrigger;

	private PostProcessTrigger? FightingPhase2PostProcessTrigger;

	private PostProcessTrigger? FightingPhase3PostProcessTrigger;

	private string? StringKey;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Battle/WuYinQuBattleActor.WuYinQuBattleActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_当前状态;

	private static int __PropertyOffset_是否已经初始化;

	private static int __PropertyOffset_ReferenceKuroLevelSequence;

	private static int __PropertyOffset_Root;

	private static int __PropertyOffset_IdleInnerBox1;

	private static int __PropertyOffset_IdleInnerBox2;

	private static int __PropertyOffset_IdleInnerPostProcess;

	private static int __PropertyOffset_IdleOuterBox1;

	private static int __PropertyOffset_IdleOuterBox2;

	private static int __PropertyOffset_IdleOuterPostProcess;

	private static int __PropertyOffset_FightingPhase1Box1;

	private static int __PropertyOffset_FightingPhase1Box2;

	private static int __PropertyOffset_FightingPhase1PostProcess;

	private static int __PropertyOffset_FightingPhase2Box1;

	private static int __PropertyOffset_FightingPhase2Box2;

	private static int __PropertyOffset_FightingPhase2PostProcess;

	private static int __PropertyOffset_FightingPhase3Box1;

	private static int __PropertyOffset_FightingPhase3Box2;

	private static int __PropertyOffset_FightingPhase3PostProcess;

	private static int __PropertyOffset_WuYinQuFightingData;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string 当前状态
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前状态));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_当前状态), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string 是否已经初始化
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否已经初始化));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否已经初始化), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AKuroLevelSequenceActor? ReferenceKuroLevelSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKuroLevelSequenceActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReferenceKuroLevelSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ReferenceKuroLevelSequence), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe USceneComponent? Root
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? IdleInnerBox1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerBox1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerBox1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? IdleInnerBox2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerBox2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerBox2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroPostProcessComponent? IdleInnerPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleInnerPostProcess), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? IdleOuterBox1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterBox1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterBox1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? IdleOuterBox2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterBox2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterBox2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroPostProcessComponent? IdleOuterPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleOuterPostProcess), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase1Box1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1Box1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1Box1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase1Box2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1Box2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1Box2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroPostProcessComponent? FightingPhase1PostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1PostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase1PostProcess), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase2Box1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2Box1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2Box1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase2Box2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2Box2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2Box2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroPostProcessComponent? FightingPhase2PostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2PostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase2PostProcess), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase3Box1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3Box1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3Box1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBoxComponent? FightingPhase3Box2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3Box2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3Box2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroPostProcessComponent? FightingPhase3PostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3PostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FightingPhase3PostProcess), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe PDA_WuYinQuBattleData_C? WuYinQuFightingData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PDA_WuYinQuBattleData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_WuYinQuFightingData), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 手动初始化()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("手动初始化"), StaticClass(), ref num, ref num2))
		{
			手动初始化_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 手动初始化_Implementation()
	{
		RenderModuleController.Instance.AddWuYinQuBattleActor(this);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 显示Debug线框()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("显示Debug线框"), StaticClass(), ref num, ref num2))
		{
			显示Debug线框_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 显示Debug线框_Implementation()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		RoleTriggerController.Instance.DebugTestWorldDone();
		IdleOuterBox1.LineThickness = 20f;
		((UShapeComponent)IdleOuterBox1).ShapeColor = new FColor((byte)0, (byte)223, (byte)83, byte.MaxValue);
		((USceneComponent)IdleOuterBox1).SetHiddenInGame(false, false);
		IdleOuterBox2.LineThickness = 10f;
		((UShapeComponent)IdleOuterBox2).ShapeColor = new FColor((byte)0, (byte)223, (byte)83, byte.MaxValue);
		((USceneComponent)IdleOuterBox2).SetHiddenInGame(false, false);
		IdleInnerBox1.LineThickness = 20f;
		((UShapeComponent)IdleInnerBox1).ShapeColor = new FColor((byte)0, (byte)223, (byte)83, byte.MaxValue);
		((USceneComponent)IdleInnerBox1).SetHiddenInGame(false, false);
		IdleInnerBox2.LineThickness = 10f;
		((UShapeComponent)IdleInnerBox2).ShapeColor = new FColor((byte)0, (byte)223, (byte)83, byte.MaxValue);
		((USceneComponent)IdleInnerBox2).SetHiddenInGame(false, false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换到清空状态()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换到清空状态"), StaticClass(), ref num, ref num2))
		{
			切换到清空状态_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 切换到清空状态_Implementation()
	{
		RenderModuleController.Instance.SetBattleState(GetKey(), EWuYinQuState.Nothing);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换到静止状态()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换到静止状态"), StaticClass(), ref num, ref num2))
		{
			切换到静止状态_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 切换到静止状态_Implementation()
	{
		RenderModuleController.Instance.SetBattleState(GetKey(), EWuYinQuState.StateIdle);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换到战斗阶段1()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换到战斗阶段1"), StaticClass(), ref num, ref num2))
		{
			切换到战斗阶段1_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 切换到战斗阶段1_Implementation()
	{
		RenderModuleController.Instance.SetBattleState(GetKey(), EWuYinQuState.StateFighting1);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换到战斗阶段2()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换到战斗阶段2"), StaticClass(), ref num, ref num2))
		{
			切换到战斗阶段2_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 切换到战斗阶段2_Implementation()
	{
		RenderModuleController.Instance.SetBattleState(GetKey(), EWuYinQuState.StateFighting2);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void 切换到战斗阶段3()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("切换到战斗阶段3"), StaticClass(), ref num, ref num2))
		{
			切换到战斗阶段3_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void 切换到战斗阶段3_Implementation()
	{
		RenderModuleController.Instance.SetBattleState(GetKey(), EWuYinQuState.StateFighting3);
	}

	public void ChangeState(EWuYinQuState state, bool instantTransition = false)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInit)
		{
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, "没有初始化WuYinQuBattle: key:" + ((object)((AKuroWuYinQuActorBase)this).Key/*cast due to constrained. prefix*/).ToString(), default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (CurrentBattleState == state)
			{
				return;
			}
			LastBattleState = CurrentBattleState;
			CurrentBattleState = state;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("fromState", LastBattleState);
			buffer[1] = ("toState", CurrentBattleState);
			instance.Info((ELogModule)78, (ELogAuthor)11, "BOSS战切换状态 from:", (ReadOnlySpan<(string, object)>)buffer);
			switch (state)
			{
			case EWuYinQuState.StateIdle:
			{
				if (instantTransition)
				{
					StateMachine.Switch(EWuYinQuBattleState.Idle);
				}
				else
				{
					StateMachine.Switch(EWuYinQuBattleState.FightingToIdle);
				}
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("Key", ((AKuroWuYinQuActorBase)this).Key);
				buffer4[1] = ("Instant", instantTransition);
				instance4.Info((ELogModule)78, (ELogAuthor)11, "切换Fighting to Idle:", (ReadOnlySpan<(string, object)>)buffer4);
				break;
			}
			case EWuYinQuState.StateFighting1:
			{
				if (instantTransition)
				{
					StateMachine.Switch(EWuYinQuBattleState.Fighting1);
				}
				else
				{
					StateMachine.Switch(EWuYinQuBattleState.IdleToFighting);
				}
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("Key", ((AKuroWuYinQuActorBase)this).Key);
				buffer3[1] = ("Instant", instantTransition);
				instance3.Info((ELogModule)78, (ELogAuthor)11, "切换Idle To Fighting1:", (ReadOnlySpan<(string, object)>)buffer3);
				break;
			}
			case EWuYinQuState.StateFighting2:
			{
				if (instantTransition)
				{
					StateMachine.Switch(EWuYinQuBattleState.Fighting2);
				}
				else
				{
					StateMachine.Switch(EWuYinQuBattleState.FightingToFighting);
				}
				Log instance5 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
				buffer5[0] = ("Key", ((AKuroWuYinQuActorBase)this).Key);
				buffer5[1] = ("Instant", instantTransition);
				instance5.Info((ELogModule)78, (ELogAuthor)11, "切换Fighting1 to Fighting2:", (ReadOnlySpan<(string, object)>)buffer5);
				break;
			}
			case EWuYinQuState.StateFighting3:
			{
				if (instantTransition)
				{
					StateMachine.Switch(EWuYinQuBattleState.Fighting3);
				}
				else
				{
					StateMachine.Switch(EWuYinQuBattleState.FightingToFighting);
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Key", ((AKuroWuYinQuActorBase)this).Key);
				buffer2[1] = ("Instant", instantTransition);
				instance2.Info((ELogModule)78, (ELogAuthor)11, "切换Fighting2 to Fighting3:", (ReadOnlySpan<(string, object)>)buffer2);
				break;
			}
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		if (ModelManager.Instance.IsInit)
		{
			RenderModuleController.Instance.AddWuYinQuBattleActor(this);
		}
		else
		{
			RenderModuleController.Instance.AddWuYinQuBattleActorWaiting(this);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveEndPlay(EEndPlayReason endPlayReason)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(WuYinQuBattleActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveEndPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveEndPlay_Implementation(endPlayReason);
			return;
		}
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveEndPlay_FunctionParams)ptr).EndPlayReason = (TEnumAsByte<EEndPlayReason>)(byte)endPlayReason;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "Receive End Play Battle Actor:", new ReadOnlySpan<(string, object)>(("Key", (object)((AKuroWuYinQuActorBase)this).Key)));
		RenderModuleController.Instance.RemoveWuYinQuBattleActor(this);
		IsInit = false;
		是否已经初始化 = "无";
		CurrentBattleState = EWuYinQuState.StateIdle;
		LastBattleState = EWuYinQuState.StateIdle;
		if (IdleInnerPostProcessTrigger != null)
		{
			IdleInnerPostProcessTrigger.Dispose();
		}
		if (IdleOuterPostProcessTrigger != null)
		{
			IdleOuterPostProcessTrigger.Dispose();
		}
		if (FightingPhase1PostProcessTrigger != null)
		{
			FightingPhase1PostProcessTrigger.Dispose();
		}
		if (FightingPhase2PostProcessTrigger != null)
		{
			FightingPhase2PostProcessTrigger.Dispose();
		}
		if (FightingPhase3PostProcessTrigger != null)
		{
			FightingPhase3PostProcessTrigger.Dispose();
		}
	}

	public AKuroLevelSequenceActor? GetKuroLevelSequenceActor()
	{
		AKuroLevelSequenceActor? referenceKuroLevelSequence = ReferenceKuroLevelSequence;
		if (referenceKuroLevelSequence != null && ((UnrealObject)referenceKuroLevelSequence).IsValid())
		{
			return ReferenceKuroLevelSequence;
		}
		return null;
	}

	public EWuYinQuState GetCurrentBattleState()
	{
		return CurrentBattleState;
	}

	public EWuYinQuState GetLastBattleState()
	{
		return LastBattleState;
	}

	public bool IsInitialize()
	{
		return IsInit;
	}

	public string GetKey()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (StringKey == null)
		{
			StringKey = ((object)((AKuroWuYinQuActorBase)this).Key/*cast due to constrained. prefix*/).ToString();
		}
		return StringKey;
	}

	public void Tick(float delta)
	{
		if (IsInit)
		{
			StateMachine.Update(delta);
			if (IdleInnerPostProcessTrigger != null)
			{
				IdleInnerPostProcessTrigger.Tick(delta);
			}
			if (IdleOuterPostProcessTrigger != null)
			{
				IdleOuterPostProcessTrigger.Tick(delta);
			}
			if (FightingPhase1PostProcessTrigger != null)
			{
				FightingPhase1PostProcessTrigger.Tick(delta);
			}
			if (FightingPhase2PostProcessTrigger != null)
			{
				FightingPhase2PostProcessTrigger.Tick(delta);
			}
			if (FightingPhase3PostProcessTrigger != null)
			{
				FightingPhase3PostProcessTrigger.Tick(delta);
			}
		}
	}

	public bool Init()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (IsInit)
		{
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, $"已经初始化过了 handleId: Key:{((AKuroWuYinQuActorBase)this).Key}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		PDA_WuYinQuBattleData_C? wuYinQuFightingData = WuYinQuFightingData;
		if (wuYinQuFightingData == null || !((UnrealObject)wuYinQuFightingData).IsValid())
		{
			Log.Instance.Error((ELogModule)78, (ELogAuthor)11, $"无音区战斗数据无效 handleId: Key:{((AKuroWuYinQuActorBase)this).Key}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CurrentBattleState = EWuYinQuState.StateIdle;
		LastBattleState = EWuYinQuState.StateIdle;
		StateMachine = new StateMachine<WuYinQuBattleActor, EWuYinQuBattleState>(this, (Action<EWuYinQuBattleState, EWuYinQuBattleState>)null);
		StateMachine.AddState<WuYinQuBattleStateIdle>(EWuYinQuBattleState.Idle, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateFighting1>(EWuYinQuBattleState.Fighting1, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateFighting2>(EWuYinQuBattleState.Fighting2, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateFighting3>(EWuYinQuBattleState.Fighting3, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateIdleToFighting>(EWuYinQuBattleState.IdleToFighting, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateFightingToFighting>(EWuYinQuBattleState.FightingToFighting, (IEntityArgs)null);
		StateMachine.AddState<WuYinQuBattleStateFightingToIdle>(EWuYinQuBattleState.FightingToIdle, (IEntityArgs)null);
		InitComponents();
		StateMachine.Start(EWuYinQuBattleState.Idle);
		IsInit = true;
		是否已经初始化 = "已经初始化";
		Log.Instance.Info((ELogModule)78, (ELogAuthor)11, "初始化无音区状态成功:", new ReadOnlySpan<(string, object)>(("Key", (object)GetKey())));
		return true;
	}

	private void InitComponents()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		((UPostProcessComponent)IdleInnerPostProcess).BlendWeight = 0f;
		((UPostProcessComponent)IdleInnerPostProcess).bUnbound = true;
		((UPostProcessComponent)IdleOuterPostProcess).BlendWeight = 0f;
		((UPostProcessComponent)IdleOuterPostProcess).bUnbound = true;
		((UPostProcessComponent)FightingPhase1PostProcess).BlendWeight = 0f;
		((UPostProcessComponent)FightingPhase1PostProcess).bUnbound = true;
		((UPostProcessComponent)FightingPhase2PostProcess).BlendWeight = 0f;
		((UPostProcessComponent)FightingPhase2PostProcess).bUnbound = true;
		((UPostProcessComponent)FightingPhase3PostProcess).BlendWeight = 0f;
		((UPostProcessComponent)FightingPhase3PostProcess).bUnbound = true;
		PDA_WuYinQuBattleData_C? wuYinQuFightingData = WuYinQuFightingData;
		if (wuYinQuFightingData != null)
		{
			PDA_WuYinQuBattleIdleData_C? wuYinQuIdleData = wuYinQuFightingData.WuYinQuIdleData;
			if (((wuYinQuIdleData != null) ? new bool?(((UnrealObject)wuYinQuIdleData).IsValid()) : ((bool?)null)) == true)
			{
				IdleInnerPostProcess.WeatherDataAsset = WuYinQuFightingData.WuYinQuIdleData.AtmosInnerData;
				UKuroWeatherDataAsset weatherDataAsset = IdleInnerPostProcess.WeatherDataAsset;
				if (weatherDataAsset != null && ((UnrealObject)weatherDataAsset).IsValid())
				{
					float triggerInnerSize = WuYinQuFightingData.TriggerInnerSize;
					FVectorDouble val = new FVectorDouble((double)(triggerInnerSize + WuYinQuBattleConfig.TriggerThreshold.X), (double)(triggerInnerSize + WuYinQuBattleConfig.TriggerThreshold.Y), (double)(triggerInnerSize + WuYinQuBattleConfig.TriggerThreshold.Z));
					((USceneComponent)IdleInnerBox1).D_SetRelativeScale3D(new FVectorDouble((double)triggerInnerSize, (double)triggerInnerSize, (double)triggerInnerSize));
					((USceneComponent)IdleInnerBox2).D_SetRelativeScale3D(val);
					IdleInnerPostProcessTrigger = new PostProcessTrigger();
					IdleInnerPostProcessTrigger.Init(IdleInnerBox1, IdleInnerBox2, IdleInnerPostProcess, 3.5, EWuYinQuState.StateIdle, GetKey());
				}
				IdleOuterPostProcess.WeatherDataAsset = WuYinQuFightingData.WuYinQuIdleData.AtmosOuterData;
				UKuroWeatherDataAsset weatherDataAsset2 = IdleOuterPostProcess.WeatherDataAsset;
				if (weatherDataAsset2 != null && ((UnrealObject)weatherDataAsset2).IsValid())
				{
					float triggerOuterSize = WuYinQuFightingData.TriggerOuterSize;
					FVectorDouble val2 = new FVectorDouble((double)(triggerOuterSize + WuYinQuBattleConfig.TriggerThreshold.X), (double)(triggerOuterSize + WuYinQuBattleConfig.TriggerThreshold.Y), (double)(triggerOuterSize + WuYinQuBattleConfig.TriggerThreshold.Z));
					((USceneComponent)IdleOuterBox1).D_SetRelativeScale3D(new FVectorDouble((double)triggerOuterSize, (double)triggerOuterSize, (double)triggerOuterSize));
					((USceneComponent)IdleOuterBox2).D_SetRelativeScale3D(val2);
					IdleOuterPostProcessTrigger = new PostProcessTrigger();
					IdleOuterPostProcessTrigger.Init(IdleOuterBox1, IdleOuterBox2, IdleOuterPostProcess, 3.5, EWuYinQuState.StateIdle, GetKey());
				}
			}
		}
		PDA_WuYinQuBattleData_C? wuYinQuFightingData2 = WuYinQuFightingData;
		if (wuYinQuFightingData2 != null)
		{
			PDA_WuYinQuBattleFightingData_C? wuYinQuFightingData3 = wuYinQuFightingData2.WuYinQuFightingData1;
			if (((wuYinQuFightingData3 != null) ? new bool?(((UnrealObject)wuYinQuFightingData3).IsValid()) : ((bool?)null)) == true)
			{
				FightingPhase1PostProcess.WeatherDataAsset = WuYinQuFightingData.WuYinQuFightingData1.AtmosFightingData;
				UKuroWeatherDataAsset weatherDataAsset3 = FightingPhase1PostProcess.WeatherDataAsset;
				if (weatherDataAsset3 != null && ((UnrealObject)weatherDataAsset3).IsValid())
				{
					float triggerOuterSize2 = WuYinQuFightingData.TriggerOuterSize;
					FVectorDouble val3 = new FVectorDouble((double)(triggerOuterSize2 + WuYinQuBattleConfig.TriggerThreshold.X), (double)(triggerOuterSize2 + WuYinQuBattleConfig.TriggerThreshold.Y), (double)(triggerOuterSize2 + WuYinQuBattleConfig.TriggerThreshold.Z));
					((USceneComponent)FightingPhase1Box1).D_SetRelativeScale3D(new FVectorDouble((double)triggerOuterSize2, (double)triggerOuterSize2, (double)triggerOuterSize2));
					((USceneComponent)FightingPhase1Box2).D_SetRelativeScale3D(val3);
					FightingPhase1PostProcessTrigger = new PostProcessTrigger();
					FightingPhase1PostProcessTrigger.Init(FightingPhase1Box1, FightingPhase1Box2, FightingPhase1PostProcess, 3.5, EWuYinQuState.StateFighting1, GetKey());
				}
			}
		}
		PDA_WuYinQuBattleData_C? wuYinQuFightingData4 = WuYinQuFightingData;
		if (wuYinQuFightingData4 != null)
		{
			PDA_WuYinQuBattleFightingData_C? wuYinQuFightingData5 = wuYinQuFightingData4.WuYinQuFightingData2;
			if (((wuYinQuFightingData5 != null) ? new bool?(((UnrealObject)wuYinQuFightingData5).IsValid()) : ((bool?)null)) == true)
			{
				FightingPhase2PostProcess.WeatherDataAsset = WuYinQuFightingData.WuYinQuFightingData2.AtmosFightingData;
				UKuroWeatherDataAsset weatherDataAsset4 = FightingPhase2PostProcess.WeatherDataAsset;
				if (weatherDataAsset4 != null && ((UnrealObject)weatherDataAsset4).IsValid())
				{
					float triggerOuterSize3 = WuYinQuFightingData.TriggerOuterSize;
					FVectorDouble val4 = new FVectorDouble((double)(triggerOuterSize3 + WuYinQuBattleConfig.TriggerThreshold.X), (double)(triggerOuterSize3 + WuYinQuBattleConfig.TriggerThreshold.Y), (double)(triggerOuterSize3 + WuYinQuBattleConfig.TriggerThreshold.Z));
					((USceneComponent)FightingPhase2Box1).D_SetRelativeScale3D(new FVectorDouble((double)triggerOuterSize3, (double)triggerOuterSize3, (double)triggerOuterSize3));
					((USceneComponent)FightingPhase2Box2).D_SetRelativeScale3D(val4);
					FightingPhase2PostProcessTrigger = new PostProcessTrigger();
					FightingPhase2PostProcessTrigger.Init(FightingPhase2Box1, FightingPhase2Box2, FightingPhase2PostProcess, 3.5, EWuYinQuState.StateFighting2, GetKey());
				}
			}
		}
		PDA_WuYinQuBattleData_C? wuYinQuFightingData6 = WuYinQuFightingData;
		if (wuYinQuFightingData6 == null)
		{
			return;
		}
		PDA_WuYinQuBattleFightingData_C? wuYinQuFightingData7 = wuYinQuFightingData6.WuYinQuFightingData3;
		if (((wuYinQuFightingData7 != null) ? new bool?(((UnrealObject)wuYinQuFightingData7).IsValid()) : ((bool?)null)) == true)
		{
			FightingPhase3PostProcess.WeatherDataAsset = WuYinQuFightingData.WuYinQuFightingData3.AtmosFightingData;
			UKuroWeatherDataAsset weatherDataAsset5 = FightingPhase3PostProcess.WeatherDataAsset;
			if (weatherDataAsset5 != null && ((UnrealObject)weatherDataAsset5).IsValid())
			{
				float triggerOuterSize4 = WuYinQuFightingData.TriggerOuterSize;
				FVectorDouble val5 = new FVectorDouble((double)(triggerOuterSize4 + WuYinQuBattleConfig.TriggerThreshold.X), (double)(triggerOuterSize4 + WuYinQuBattleConfig.TriggerThreshold.Y), (double)(triggerOuterSize4 + WuYinQuBattleConfig.TriggerThreshold.Z));
				((USceneComponent)FightingPhase3Box1).D_SetRelativeScale3D(new FVectorDouble((double)triggerOuterSize4, (double)triggerOuterSize4, (double)triggerOuterSize4));
				((USceneComponent)FightingPhase3Box2).D_SetRelativeScale3D(val5);
				FightingPhase3PostProcessTrigger = new PostProcessTrigger();
				FightingPhase3PostProcessTrigger.Init(FightingPhase3Box1, FightingPhase3Box2, FightingPhase3PostProcess, 3.5, EWuYinQuState.StateFighting3, GetKey());
			}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Battle/WuYinQuBattleActor.WuYinQuBattleActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public WuYinQuBattleActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public WuYinQuBattleActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected WuYinQuBattleActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_手动初始化_Implementation()
	{
		手动初始化_Implementation();
	}

	protected virtual void __CPPCALL_显示Debug线框_Implementation()
	{
		显示Debug线框_Implementation();
	}

	protected virtual void __CPPCALL_切换到清空状态_Implementation()
	{
		切换到清空状态_Implementation();
	}

	protected virtual void __CPPCALL_切换到静止状态_Implementation()
	{
		切换到静止状态_Implementation();
	}

	protected virtual void __CPPCALL_切换到战斗阶段1_Implementation()
	{
		切换到战斗阶段1_Implementation();
	}

	protected virtual void __CPPCALL_切换到战斗阶段2_Implementation()
	{
		切换到战斗阶段2_Implementation();
	}

	protected virtual void __CPPCALL_切换到战斗阶段3_Implementation()
	{
		切换到战斗阶段3_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		ReceiveEndPlay_Implementation(endPlayReason);
	}
}
