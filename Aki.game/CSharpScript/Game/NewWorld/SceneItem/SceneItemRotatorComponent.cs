using System;
using System.Collections;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemRotatorComponent : EntityComponent
{
	private enum ERotatorRunPhase
	{
		None,
		RotatingToStart,
		PlayingRotationList
	}

	private const double START_ROTATION_TOLERANCE = 0.1;

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemStateComponent? StateComp;

	private LevelTagComponent? TagComp;

	private UeSceneItemMoveTickManagerComponent? UeTickComp;

	private UKuroSceneItemMoveComponent? UeMoveComp;

	private Dictionary<int, IStateRotationConfig>? StateRotationConfigMap;

	private Dictionary<string, UCurveFloat?>? CurveMap;

	private Dictionary<string, AActor?>? RotatePointMap;

	private Dictionary<string, int>? LoadCurveHandleMap;

	private bool IsAllCurvesLoaded;

	private bool IsAllActorsLoaded;

	private bool IsRotationDataInit;

	private int CurStateTagId;

	private Dictionary<string, Rotator>? ActorBornRotationMap;

	private int PauseRotateStateId;

	private bool NeedTickOutside;

	private ERotatorRunPhase RunPhase;

	private int RotatingToStartStateId;

	private bool IsStoppingForStateSwitch;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemRotatorComponent>();
		object? obj = ((param is RotatorComponent2) ? param : null);
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		StateRotationConfigMap = new Dictionary<int, IStateRotationConfig>();
		foreach (IStateRotationConfig item in ((RotatorComponent2)obj).Config)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(item.State);
			if (tagIdByName == 0)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 配置出错，找不到" + item.State + "对应的状态Id", new ReadOnlySpan<(string, object)>(("PbDataId", (object)CreatureDataComp?.GetPbDataId())));
				return false;
			}
			List<IRotationConfig> obj2 = ((item.RotationConfig != null && item.RotationConfig.Count > 0) ? item.RotationConfig : null);
			List<IKeyRotatorConfig> list = ((item.KeyRotatorConfig != null && item.KeyRotatorConfig.Count > 0) ? item.KeyRotatorConfig : null);
			List<IAxisAngleMethodConfig> axisAngleMethodConfig = item.AxisAngleMethodConfig;
			List<IAxisAngleMethodConfig> list2 = ((axisAngleMethodConfig != null && axisAngleMethodConfig.Count > 0) ? item.AxisAngleMethodConfig : null);
			int num = ((obj2 != null) ? 1 : 0) + ((list != null) ? 1 : 0) + ((list2 != null) ? 1 : 0);
			if (num > 1)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("State", item.State);
				instance.Warn((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 该状态同时存在多种旋转配置列表，配置有误，跳过该状态的配置", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (num == 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer2[1] = ("State", item.State);
				instance2.Warn((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 该状态的旋转配置列表为空，跳过该状态的配置", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				StateRotationConfigMap[tagIdByName] = item;
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少SceneItemActorComponent", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (ActorComp.Owner == null)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体的SceneItemActorComponent.Owner不可用", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		FName groupName = ((EntityComponent)this).Entity.GameBudgetConfig.GroupName;
		Nullable dynamicFName = FNameUtil.GetDynamicFName("MoveSceneItemEntity");
		if (dynamicFName.HasValue && groupName == dynamicFName.GetValueOrDefault())
		{
			NeedTickOutside = true;
		}
		UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass()));
		UeMoveComp = (UKuroSceneItemMoveComponent?)(object)((componentByClass is UKuroSceneItemMoveComponent) ? componentByClass : null);
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp == null || !((UnrealObject)ueMoveComp).IsValid())
		{
			AActor? owner = ActorComp.Owner;
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass());
			FTransform val2 = new FTransform();
			UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, default(FName));
			UeMoveComp = (UKuroSceneItemMoveComponent?)(object)((val3 is UKuroSceneItemMoveComponent) ? val3 : null);
			UKuroSceneItemMoveComponent? ueMoveComp2 = UeMoveComp;
			if (ueMoveComp2 == null || !((UnrealObject)ueMoveComp2).IsValid())
			{
				Log instance3 = Log.Instance;
				(string, object) reference3 = ("PbDataId", CreatureDataComp?.GetPbDataId());
				instance3.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体Actor缺少KuroSceneItemMoveComponent，且动态创建失败", new ReadOnlySpan<(string, object)>(in reference3));
				return false;
			}
			UeMoveComp.Kuro_SetGravityDirect(ActorComp.ActorGravityDirectProxy.ToUeVectorOld());
			UeMoveComp.SetTickingMoveEnable(false);
			if (NeedTickOutside)
			{
				((UActorComponent)UeMoveComp).SetKuroOnlyTickOutside(true);
			}
		}
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (StateComp == null)
		{
			Log instance4 = Log.Instance;
			(string, object) reference4 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance4.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少SceneItemStateComponent", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (TagComp == null)
		{
			Log instance5 = Log.Instance;
			(string, object) reference5 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance5.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少LevelTagComponent", new ReadOnlySpan<(string, object)>(in reference5));
			return false;
		}
		UeTickComp = ((EntityComponent)this).Entity.GetComponent<UeSceneItemMoveTickManagerComponent>();
		if (UeTickComp == null)
		{
			Log instance6 = Log.Instance;
			(string, object) reference6 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance6.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少UeSceneItemMoveTickManagerComponent", new ReadOnlySpan<(string, object)>(in reference6));
			return false;
		}
		return true;
	}

	protected override void OnActivate()
	{
		IsAllCurvesLoaded = false;
		IsAllActorsLoaded = false;
		IsRotationDataInit = false;
		SetAndLoadCurves();
		SetAndLoadActors();
		if (!IsRotationDataInit && IsAllCurvesLoaded && IsAllActorsLoaded)
		{
			InitRotationData();
		}
	}

	protected override void OnTick(float delta)
	{
		if (NeedTickOutside)
		{
			UeTickComp?.TickMovement(delta);
		}
	}

	protected override void OnDisable(string reason)
	{
		IsAllActorsLoaded = false;
		IsRotationDataInit = false;
		CurStateTagId = 0;
		PauseRotateStateId = 0;
		RunPhase = ERotatorRunPhase.None;
		RotatingToStartStateId = 0;
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp != null && ueMoveComp.IsRotating())
		{
			UeMoveComp.StopRotate((EKuroSceneItemStopRotateMethod)0, true);
		}
		ResetRotationRunState();
	}

	protected override void OnEnable()
	{
		if (!IsAllActorsLoaded)
		{
			SetAndLoadActors();
		}
		if (!IsRotationDataInit && IsAllCurvesLoaded && IsAllActorsLoaded)
		{
			InitRotationData();
		}
	}

	private void SetAndLoadCurves()
	{
		IsAllCurvesLoaded = true;
		foreach (var (_, val2) in StateRotationConfigMap)
		{
			List<IRotationConfig> list = ((val2.RotationConfig != null && val2.RotationConfig.Count > 0) ? val2.RotationConfig : null);
			List<IKeyRotatorConfig> list2 = ((val2.KeyRotatorConfig != null && val2.KeyRotatorConfig.Count > 0) ? val2.KeyRotatorConfig : null);
			List<IAxisAngleMethodConfig> axisAngleMethodConfig = val2.AxisAngleMethodConfig;
			List<IAxisAngleMethodConfig> list3 = ((axisAngleMethodConfig != null && axisAngleMethodConfig.Count > 0) ? val2.AxisAngleMethodConfig : null);
			IEnumerable<ICommonRotationConfig> enumerable;
			if (list != null)
			{
				enumerable = (IEnumerable<ICommonRotationConfig>)list;
			}
			else
			{
				enumerable = (IEnumerable<ICommonRotationConfig>)((list2 == null) ? ((IList)list3) : ((IList)list2));
			}
			if (enumerable == null)
			{
				continue;
			}
			foreach (ICommonRotationConfig item in enumerable)
			{
				if (string.IsNullOrEmpty(item.Curve))
				{
					continue;
				}
				if (CurveMap == null)
				{
					CurveMap = new Dictionary<string, UCurveFloat>();
				}
				if (!CurveMap.ContainsKey(item.Curve))
				{
					UCurveFloat loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>(item.Curve);
					if (loadedAsset != null)
					{
						CurveMap[item.Curve] = loadedAsset;
						continue;
					}
					CurveMap[item.Curve] = null;
					IsAllCurvesLoaded = false;
				}
			}
		}
		if (IsAllCurvesLoaded)
		{
			return;
		}
		if (LoadCurveHandleMap == null)
		{
			LoadCurveHandleMap = new Dictionary<string, int>();
		}
		foreach (var (text2, val4) in CurveMap)
		{
			if (val4 == null)
			{
				int value = ResourceSystem.Instance.LoadAsync<UCurveFloat>(text2, (Action<UCurveFloat, string>)SetupSingleCurve, 100, "js_undefined");
				LoadCurveHandleMap[text2] = value;
			}
		}
	}

	private void SetAndLoadActors()
	{
		IsAllActorsLoaded = false;
		foreach (IStateRotationConfig value in StateRotationConfigMap.Values)
		{
			string key = value.RotatePoint ?? "";
			if (RotatePointMap == null)
			{
				RotatePointMap = new Dictionary<string, AActor>();
			}
			if (!RotatePointMap.ContainsKey(key))
			{
				RotatePointMap[key] = null;
			}
		}
		if (!EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, SetupAllActors))
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, SetupAllActors);
		}
		if (ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			SetupAllActors();
		}
	}

	protected override bool OnEnd()
	{
		ResetRotationRunState();
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, SetupAllActors))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, SetupAllActors);
		}
		if (LoadCurveHandleMap != null)
		{
			foreach (var (_, num2) in LoadCurveHandleMap)
			{
				if (num2 != 0)
				{
					ResourceSystem.Instance.CancelAsyncLoad(num2);
				}
			}
		}
		return true;
	}

	private void ResetRotationRunState()
	{
		RunPhase = ERotatorRunPhase.None;
		RotatingToStartStateId = 0;
		IsStoppingForStateSwitch = false;
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp != null)
		{
			ueMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
		}
	}

	private void SetupSingleCurve(UCurveFloat? asset, string path)
	{
		LoadCurveHandleMap.Remove(path);
		if (asset == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CurvePath", path);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 曲线加载失败，请检查实体配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CurveMap[path] = asset;
		if (LoadCurveHandleMap.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<string, UCurveFloat> item in CurveMap)
		{
			item.Deconstruct(out var _, out var value);
			if (value == null)
			{
				return;
			}
		}
		IsAllCurvesLoaded = true;
		if (IsAllActorsLoaded)
		{
			InitRotationData();
		}
	}

	private void SetupAllActors()
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		AActor interactionMainActor = ActorComp.GetInteractionMainActor();
		if (interactionMainActor == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 找不到对应的场景交互物MainActor，请检查实体配置和预制体", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		string key;
		AActor value;
		foreach (KeyValuePair<string, AActor> item in RotatePointMap ?? new Dictionary<string, AActor>())
		{
			item.Deconstruct(out key, out value);
			string text = key;
			AActor val = (AActor)((text == "") ? ((object)interactionMainActor) : ((object)ActorComp?.GetActorInSceneInteraction(text)));
			if (val == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ActorKey", text);
				buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 找不到对应的旋转Actor，请检查实体配置和预制体", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			RotatePointMap[text] = val;
		}
		if (ActorBornRotationMap == null)
		{
			ActorBornRotationMap = new Dictionary<string, Rotator>();
			foreach (KeyValuePair<string, AActor> item2 in RotatePointMap ?? new Dictionary<string, AActor>())
			{
				item2.Deconstruct(out key, out value);
				string key2 = key;
				AActor val2 = value;
				Dictionary<string, Rotator>? actorBornRotationMap = ActorBornRotationMap;
				FTransformDouble val3 = val2.RootComponent.D_GetRelativeTransform();
				actorBornRotationMap[key2] = Rotator.Create((IRotator)(object)val3.Rotator());
			}
		}
		IsAllActorsLoaded = true;
		if (IsAllCurvesLoaded)
		{
			InitRotationData();
		}
	}

	private void InitRotationData()
	{
		if (IsRotationDataInit || !IsAllCurvesLoaded || !IsAllActorsLoaded)
		{
			return;
		}
		int newStateId = 0;
		foreach (var (num2, _) in StateRotationConfigMap)
		{
			if (TagComp.HasTag(num2))
			{
				newStateId = num2;
				break;
			}
		}
		if (!EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange))
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
		}
		IsRotationDataInit = true;
		SwitchToState(newStateId, isInit: true);
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		if (IsRotationDataInit)
		{
			SwitchToState(stateId, isInit: false);
		}
	}

	private void SwitchToState(int newStateId, bool isInit)
	{
		if (!IsRotationDataInit || (!isInit && CurStateTagId == newStateId))
		{
			return;
		}
		StateRotationConfigMap.TryGetValue(CurStateTagId, out IStateRotationConfig value);
		StateRotationConfigMap.TryGetValue(newStateId, out IStateRotationConfig value2);
		if (value != null && value.KeepLastRotation == true && value2 == null && UeMoveComp.IsRotating())
		{
			PauseRotateStateId = CurStateTagId;
			CurStateTagId = newStateId;
			UeMoveComp.SetTickingRotateEnable(false);
			return;
		}
		if (value2 != null && value2.KeepLastRotation == true && newStateId == PauseRotateStateId && value == null && !UeMoveComp.IsRotating())
		{
			PauseRotateStateId = 0;
			CurStateTagId = newStateId;
			UeMoveComp.SetTickingRotateEnable(true);
			return;
		}
		bool flag = newStateId != 0 && StateRotationConfigMap.ContainsKey(newStateId);
		if (UeMoveComp.IsRotating())
		{
			IsStoppingForStateSwitch = true;
			UeMoveComp.StopRotate((EKuroSceneItemStopRotateMethod)0, !flag);
			IsStoppingForStateSwitch = false;
		}
		CurStateTagId = newStateId;
		if (flag && !UeMoveComp.IsRotating())
		{
			StartStateRotation(newStateId);
		}
	}

	private void StartStateRotation(int stateId)
	{
		if (!TryStartConfiguredStartRotation(stateId))
		{
			StartRotationList(stateId);
		}
	}

	private bool TryStartConfiguredStartRotation(int stateId)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		StateRotationConfigMap.TryGetValue(stateId, out IStateRotationConfig value);
		IStartRotationConfig val = ((value != null) ? value.StartRotationConfig : null);
		if (value == null || val == null)
		{
			return false;
		}
		if (val.AngularSpeed <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("StateId", stateId);
			buffer[1] = ("AngularSpeed", val.AngularSpeed);
			buffer[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)101, "[SceneItemRotatorComponent] 起始朝向角速度必须大于0", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AActor val2 = ((!string.IsNullOrEmpty(value.RotatePoint)) ? RotatePointMap.GetValueOrDefault(value.RotatePoint) : ActorComp.GetInteractionMainActor());
		Rotator val3 = ActorBornRotationMap[value.RotatePoint ?? ""];
		Rotator val4 = Rotator.Create(val.TargetRotation.Y.GetValueOrDefault(), val.TargetRotation.Z.GetValueOrDefault(), val.TargetRotation.X.GetValueOrDefault()).AdditionEqual((IRotator)(object)val3);
		FTransformDouble val5 = val2.RootComponent.D_GetRelativeTransform();
		Rotator val6 = Rotator.Create((IRotator)(object)val5.Rotator());
		float num = (float)(Quat.AngularDistance(val6.Quaternion((Quat)null), val4.Quaternion((Quat)null)) * 57.295780181884766);
		if ((double)num <= 0.1)
		{
			return false;
		}
		if (!UeMoveComp.InitRotationData(val2, false))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer2[2] = ("StateId", stateId);
			instance2.Error((ELogModule)76, (ELogAuthor)101, "[SceneItemRotatorComponent] 初始化起始朝向旋转数据失败", (ReadOnlySpan<(string, object)>)buffer2);
			return true;
		}
		float num2 = num / val.AngularSpeed;
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		FRotator val7 = val6.ToUeRotator();
		FRotator val8 = val4.ToUeRotator();
		if (!ueMoveComp.AddRotationStep(ref val7, ref val8, num2, 0f, (UCurveFloat)null))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			buffer3[2] = ("StateId", stateId);
			instance3.Error((ELogModule)76, (ELogAuthor)101, "[SceneItemRotatorComponent] 添加起始朝向旋转步骤失败", (ReadOnlySpan<(string, object)>)buffer3);
			return true;
		}
		RunPhase = ERotatorRunPhase.RotatingToStart;
		RotatingToStartStateId = stateId;
		UeMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
		UeMoveComp.OnRotateStopCallback.Add((Action)OnRotateStop);
		if (!UeMoveComp.StartRotate())
		{
			UeMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
			RunPhase = ERotatorRunPhase.None;
			RotatingToStartStateId = 0;
			return true;
		}
		return true;
	}

	private void StartRotationList(int stateId)
	{
		if (CurStateTagId != stateId || UeMoveComp.IsRotating() || !StateRotationConfigMap.TryGetValue(stateId, out IStateRotationConfig value))
		{
			return;
		}
		AActor val = ((!string.IsNullOrEmpty(value.RotatePoint)) ? RotatePointMap.GetValueOrDefault(value.RotatePoint) : ActorComp.GetInteractionMainActor());
		if (!UeMoveComp.InitRotationData(val, value.IsLoop))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("StateId", stateId);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 初始化旋转数据失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Rotator targetBornRotation = ActorBornRotationMap[value.RotatePoint ?? ""];
		List<IRotationConfig> rotationConfig = value.RotationConfig;
		if (rotationConfig != null && rotationConfig.Count > 0)
		{
			AddAxisAngleRotationSteps(rotationConfig, val, targetBornRotation, stateId);
		}
		else
		{
			List<IKeyRotatorConfig> keyRotatorConfig = value.KeyRotatorConfig;
			if (keyRotatorConfig != null && keyRotatorConfig.Count > 0)
			{
				AddKeyRotatorRotationSteps(keyRotatorConfig, val, targetBornRotation, stateId);
			}
			else
			{
				List<IAxisAngleMethodConfig> axisAngleMethodConfig = value.AxisAngleMethodConfig;
				if (axisAngleMethodConfig == null || axisAngleMethodConfig.Count <= 0)
				{
					return;
				}
				AddFullAxisAngleRotationSteps(axisAngleMethodConfig, val, targetBornRotation, stateId);
			}
		}
		RunPhase = ERotatorRunPhase.PlayingRotationList;
		UeMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
		UeMoveComp.OnRotateStopCallback.Add((Action)OnRotateStop);
		if (!UeMoveComp.StartRotate())
		{
			UeMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
			RunPhase = ERotatorRunPhase.None;
		}
	}

	private void AddAxisAngleRotationSteps(List<IRotationConfig> configs, AActor targetActor, Rotator targetBornRotation, int stateId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = targetActor.RootComponent.D_GetRelativeTransform();
		Rotator val2 = Rotator.Create((IRotator)(object)val.Rotator());
		for (int i = 0; i < configs.Count; i++)
		{
			IRotationConfig val3 = configs[i];
			Rotator val4 = Rotator.Create((IRotator)(object)UKismetMathLibrary.D_RotatorFromAxisAndAngle(Vector.Create((double)val3.Axis.X.GetValueOrDefault(), (double)val3.Axis.Y.GetValueOrDefault(), (double)val3.Axis.Z.GetValueOrDefault()).ToUeVector(false), val3.Angle));
			UCurveFloat val5 = ((!string.IsNullOrEmpty(((ICommonRotationConfig)val3).Curve)) ? CurveMap.GetValueOrDefault(((ICommonRotationConfig)val3).Curve) : null);
			Rotator val6 = null;
			Rotator val7 = null;
			if ((int)((ICommonRotationConfig)val3).Type == 0)
			{
				val6 = Rotator.Create((IRotator)(object)val2);
				Rotator val8 = val4;
				val7 = Rotator.Create((IRotator)(object)val6).AdditionEqual((IRotator)(object)val8);
				val2 = val7;
			}
			else if ((int)((ICommonRotationConfig)val3).Type == 1)
			{
				val6 = Rotator.Create((IRotator)(object)val2);
				val7 = Rotator.Create((IRotator)(object)val4).AdditionEqual((IRotator)(object)targetBornRotation);
				val2 = val7;
			}
			if (val6 != null && val7 != null)
			{
				UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
				FRotator val9 = val6.ToUeRotator();
				FRotator val10 = val7.ToUeRotator();
				if (ueMoveComp.AddRotationStep(ref val9, ref val10, ((ICommonRotationConfig)val3).Time, ((ICommonRotationConfig)val3).Cd.GetValueOrDefault(), val5))
				{
					continue;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("StateId", stateId);
			buffer[1] = ("StepIndex", i);
			buffer[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 添加旋转步骤失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void AddKeyRotatorRotationSteps(List<IKeyRotatorConfig> configs, AActor targetActor, Rotator targetBornRotation, int stateId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = targetActor.RootComponent.D_GetRelativeTransform();
		Rotator val2 = Rotator.Create((IRotator)(object)val.Rotator());
		for (int i = 0; i < configs.Count; i++)
		{
			IKeyRotatorConfig val3 = configs[i];
			Rotator val4 = Rotator.Create(val3.KeyRotator.Y.GetValueOrDefault(), val3.KeyRotator.Z.GetValueOrDefault(), val3.KeyRotator.X.GetValueOrDefault());
			UCurveFloat val5 = ((!string.IsNullOrEmpty(((ICommonRotationConfig)val3).Curve)) ? CurveMap.GetValueOrDefault(((ICommonRotationConfig)val3).Curve) : null);
			Rotator val6 = null;
			Rotator val7 = null;
			if ((int)((ICommonRotationConfig)val3).Type == 0)
			{
				val6 = Rotator.Create((IRotator)(object)val2);
				Rotator val8 = val4;
				val7 = Rotator.Create((IRotator)(object)val6).AdditionEqual((IRotator)(object)val8);
				val2 = val7;
			}
			else if ((int)((ICommonRotationConfig)val3).Type == 1)
			{
				val6 = Rotator.Create((IRotator)(object)val2);
				val7 = Rotator.Create((IRotator)(object)val4).AdditionEqual((IRotator)(object)targetBornRotation);
				val2 = val7;
			}
			if (val6 != null && val7 != null)
			{
				UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
				FRotator val9 = val6.ToUeRotator();
				FRotator val10 = val7.ToUeRotator();
				if (ueMoveComp.AddRotationStep(ref val9, ref val10, ((ICommonRotationConfig)val3).Time, ((ICommonRotationConfig)val3).Cd.GetValueOrDefault(), val5))
				{
					continue;
				}
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("StateId", stateId);
			buffer[1] = ("StepIndex", i);
			buffer[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 添加旋转步骤失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void AddFullAxisAngleRotationSteps(List<IAxisAngleMethodConfig> configs, AActor targetActor, Rotator targetBornRotation, int stateId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Invalid comparison between Unknown and I4
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = targetActor.RootComponent.D_GetRelativeTransform();
		Rotator val2 = Rotator.Create((IRotator)(object)val.Rotator());
		FRotator val3 = val2.ToUeRotator();
		FQuat val4 = val3.Quaternion();
		for (int i = 0; i < configs.Count; i++)
		{
			IAxisAngleMethodConfig val5 = configs[i];
			UCurveFloat val6 = ((!string.IsNullOrEmpty(((ICommonRotationConfig)val5).Curve)) ? CurveMap.GetValueOrDefault(((ICommonRotationConfig)val5).Curve) : null);
			if ((int)((ICommonRotationConfig)val5).Type == 0)
			{
				FVector val7 = new FVector(val5.Axis.X.GetValueOrDefault(), val5.Axis.Y.GetValueOrDefault(), val5.Axis.Z.GetValueOrDefault());
				if (UeMoveComp.AddFullAxisAngleRotationStep(ref val4, ref val7, val5.Angle, ((ICommonRotationConfig)val5).Time, ((ICommonRotationConfig)val5).Cd.GetValueOrDefault(), val6))
				{
					val7.Normalize(1E-08f);
					FQuat val8 = new FQuat(ref val7, val5.Angle * ((float)Math.PI / 180f));
					FQuat normalized = val4.GetNormalized(1E-08f);
					FQuat val9 = (ref normalized) * (ref val8);
					val4 = val9.GetNormalized(1E-08f);
					Rotator val10 = val2;
					val3 = val4.Rotator();
					val10.FromUeRotator(ref val3);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("StateId", stateId);
					buffer[1] = ("StepIndex", i);
					buffer[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
					instance.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 添加完整轴角旋转步骤失败，请检查轴、角度和时间配置", (ReadOnlySpan<(string, object)>)buffer);
				}
				continue;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("StateId", stateId);
			buffer2[1] = ("StepIndex", i);
			buffer2[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 轴角法旋转配置只支持相对旋转，当前步骤按旧旋转方式执行", (ReadOnlySpan<(string, object)>)buffer2);
			Rotator val11 = Rotator.Create((IRotator)(object)UKismetMathLibrary.D_RotatorFromAxisAndAngle(Vector.Create((double)val5.Axis.X.GetValueOrDefault(), (double)val5.Axis.Y.GetValueOrDefault(), (double)val5.Axis.Z.GetValueOrDefault()).ToUeVector(false), val5.Angle));
			if ((int)((ICommonRotationConfig)val5).Type == 1)
			{
				Rotator val12 = Rotator.Create((IRotator)(object)val2);
				val2 = val11.AdditionEqual((IRotator)(object)targetBornRotation);
				val3 = val2.ToUeRotator();
				val4 = val3.Quaternion();
				UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
				val3 = val12.ToUeRotator();
				FRotator val13 = val2.ToUeRotator();
				if (ueMoveComp.AddRotationStep(ref val3, ref val13, ((ICommonRotationConfig)val5).Time, ((ICommonRotationConfig)val5).Cd.GetValueOrDefault(), val6))
				{
					continue;
				}
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("StateId", stateId);
			buffer3[1] = ("StepIndex", i);
			buffer3[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance3.Error((ELogModule)76, (ELogAuthor)40, "[SceneItemRotatorComponent] 添加旋转步骤失败", (ReadOnlySpan<(string, object)>)buffer3);
		}
	}

	private void OnRotateStop()
	{
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp != null)
		{
			ueMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
		}
		if (IsStoppingForStateSwitch)
		{
			RunPhase = ERotatorRunPhase.None;
			RotatingToStartStateId = 0;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemRotateStopped);
		}
		else if (RunPhase == ERotatorRunPhase.RotatingToStart)
		{
			int rotatingToStartStateId = RotatingToStartStateId;
			RunPhase = ERotatorRunPhase.None;
			RotatingToStartStateId = 0;
			if (CurStateTagId == rotatingToStartStateId)
			{
				StartRotationList(rotatingToStartStateId);
			}
		}
		else
		{
			RunPhase = ERotatorRunPhase.None;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemRotateStopped);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemRotatorComponent sceneItemRotatorComponent = (SceneItemRotatorComponent)(object)componentTemplate;
		if (sceneItemRotatorComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.UeTickComp == null)
		{
			UeTickComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeTickComp), "UeTickComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.UeMoveComp == null)
		{
			UeMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeMoveComp), "UeMoveComp"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.StateRotationConfigMap == null)
		{
			StateRotationConfigMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateRotationConfigMap), "StateRotationConfigMap"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.CurveMap == null)
		{
			CurveMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurveMap), "CurveMap"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.RotatePointMap == null)
		{
			RotatePointMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RotatePointMap), "RotatePointMap"))
		{
			return false;
		}
		if (sceneItemRotatorComponent.LoadCurveHandleMap == null)
		{
			LoadCurveHandleMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LoadCurveHandleMap), "LoadCurveHandleMap"))
		{
			return false;
		}
		IsAllCurvesLoaded = sceneItemRotatorComponent.IsAllCurvesLoaded;
		IsAllActorsLoaded = sceneItemRotatorComponent.IsAllActorsLoaded;
		IsRotationDataInit = sceneItemRotatorComponent.IsRotationDataInit;
		CurStateTagId = sceneItemRotatorComponent.CurStateTagId;
		if (sceneItemRotatorComponent.ActorBornRotationMap == null)
		{
			ActorBornRotationMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorBornRotationMap), "ActorBornRotationMap"))
		{
			return false;
		}
		PauseRotateStateId = sceneItemRotatorComponent.PauseRotateStateId;
		NeedTickOutside = sceneItemRotatorComponent.NeedTickOutside;
		RunPhase = sceneItemRotatorComponent.RunPhase;
		RotatingToStartStateId = sceneItemRotatorComponent.RotatingToStartStateId;
		IsStoppingForStateSwitch = sceneItemRotatorComponent.IsStoppingForStateSwitch;
		return true;
	}
}
