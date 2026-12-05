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
				Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 配置出错，找不到" + item.State + "对应的状态Id", new ReadOnlySpan<(string, object)>(("PbDataId", (object)CreatureDataComp?.GetPbDataId())));
				return false;
			}
			List<IRotationConfig> list = ((item.RotationConfig != null && item.RotationConfig.Count > 0) ? item.RotationConfig : null);
			List<IKeyRotatorConfig> list2 = ((item.KeyRotatorConfig != null && item.KeyRotatorConfig.Count > 0) ? item.KeyRotatorConfig : null);
			if (list != null && list2 != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("State", item.State);
				instance.Warn((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 该状态同时存在两种旋转配置列表，配置有误，跳过该状态的配置", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (list == null && list2 == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer2[1] = ("State", item.State);
				instance2.Warn((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 该状态的旋转配置列表为空，跳过该状态的配置", (ReadOnlySpan<(string, object)>)buffer2);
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
			instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少SceneItemActorComponent", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		if (ActorComp.Owner == null)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体的SceneItemActorComponent.Owner不可用", new ReadOnlySpan<(string, object)>(in reference2));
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
				instance3.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体Actor缺少KuroSceneItemMoveComponent，且动态创建失败", new ReadOnlySpan<(string, object)>(in reference3));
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
			instance4.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少SceneItemStateComponent", new ReadOnlySpan<(string, object)>(in reference4));
			return false;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (TagComp == null)
		{
			Log instance5 = Log.Instance;
			(string, object) reference5 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance5.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少LevelTagComponent", new ReadOnlySpan<(string, object)>(in reference5));
			return false;
		}
		UeTickComp = ((EntityComponent)this).Entity.GetComponent<UeSceneItemMoveTickManagerComponent>();
		if (UeTickComp == null)
		{
			Log instance6 = Log.Instance;
			(string, object) reference6 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance6.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 实体缺少UeSceneItemMoveTickManagerComponent", new ReadOnlySpan<(string, object)>(in reference6));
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
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp != null && ueMoveComp.IsRotating())
		{
			UeMoveComp.StopRotate((EKuroSceneItemStopRotateMethod)0, true);
		}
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
			IEnumerable<ICommonRotationConfig> enumerable = (IEnumerable<ICommonRotationConfig>)((list == null) ? ((IList)list2) : ((IList)list));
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

	private void SetupSingleCurve(UCurveFloat? asset, string path)
	{
		LoadCurveHandleMap.Remove(path);
		if (asset == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CurvePath", path);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 曲线加载失败，请检查实体配置", (ReadOnlySpan<(string, object)>)buffer);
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
			instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 找不到对应的场景交互物MainActor，请检查实体配置和预制体", new ReadOnlySpan<(string, object)>(in reference));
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
				instance2.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 找不到对应的旋转Actor，请检查实体配置和预制体", (ReadOnlySpan<(string, object)>)buffer);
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
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Invalid comparison between Unknown and I4
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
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
			UeMoveComp.StopRotate((EKuroSceneItemStopRotateMethod)0, !flag);
		}
		CurStateTagId = newStateId;
		if (!flag || UeMoveComp.IsRotating())
		{
			return;
		}
		IStateRotationConfig val = StateRotationConfigMap[newStateId];
		AActor val2 = ((!string.IsNullOrEmpty(val.RotatePoint)) ? RotatePointMap.GetValueOrDefault(val.RotatePoint) : ActorComp.GetInteractionMainActor());
		if (!UeMoveComp.InitRotationData(val2, val.IsLoop))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("StateId", newStateId);
			buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 初始化旋转数据失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Rotator val3 = ActorBornRotationMap[val.RotatePoint ?? ""];
		FTransformDouble val4 = val2.RootComponent.D_GetRelativeTransform();
		Rotator val5 = Rotator.Create((IRotator)(object)val4.Rotator());
		List<IRotationConfig> rotationConfig = val.RotationConfig;
		List<IRotationConfig> list = ((rotationConfig != null && rotationConfig.Count > 0) ? val.RotationConfig : null);
		List<IKeyRotatorConfig> keyRotatorConfig = val.KeyRotatorConfig;
		List<IKeyRotatorConfig> list2 = ((keyRotatorConfig != null && keyRotatorConfig.Count > 0) ? val.KeyRotatorConfig : null);
		int? num = ((list != null) ? new int?(list.Count) : list2?.Count);
		if (!num.HasValue)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			ICommonRotationConfig val6 = null;
			Rotator val7 = Rotator.Create();
			if (list != null)
			{
				IRotationConfig val8 = list[i];
				val6 = (ICommonRotationConfig)(object)val8;
				Vector val9 = Vector.Create((double)val8.Axis.X.GetValueOrDefault(), (double)val8.Axis.Y.GetValueOrDefault(), (double)val8.Axis.Z.GetValueOrDefault());
				FRotator val10 = UKismetMathLibrary.D_RotatorFromAxisAndAngle(val9.ToUeVector(false), val8.Angle);
				val7.FromUeRotator(ref val10);
			}
			else if (list2 != null)
			{
				IKeyRotatorConfig val11 = list2[i];
				val6 = (ICommonRotationConfig)(object)val11;
				val7.Set(val11.KeyRotator.Y.GetValueOrDefault(), val11.KeyRotator.Z.GetValueOrDefault(), val11.KeyRotator.X.GetValueOrDefault());
			}
			UCurveFloat val12 = ((!string.IsNullOrEmpty(val6.Curve)) ? CurveMap.GetValueOrDefault(val6.Curve) : null);
			Rotator val13 = null;
			Rotator val14 = null;
			if ((int)val6.Type == 0)
			{
				val13 = Rotator.Create((IRotator)(object)val5);
				Rotator val15 = val7;
				val14 = Rotator.Create((IRotator)(object)val13).AdditionEqual((IRotator)(object)val15);
				val5 = val14;
			}
			else if ((int)val6.Type == 1)
			{
				val13 = Rotator.Create((IRotator)(object)val5);
				val14 = Rotator.Create((IRotator)(object)val7).AdditionEqual((IRotator)(object)val3);
				val5 = val14;
			}
			if (val13 != null && val14 != null)
			{
				UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
				FRotator val10 = val13.ToUeRotator();
				FRotator val16 = val14.ToUeRotator();
				if (ueMoveComp.AddRotationStep(ref val10, ref val16, val6.Time, val6.Cd.GetValueOrDefault(), val12))
				{
					continue;
				}
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("StateId", newStateId);
			buffer2[1] = ("StepIndex", i);
			buffer2[2] = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)74, (ELogAuthor)40, "[SceneItemRotatorComponent] 添加旋转步骤失败", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (UeMoveComp.StartRotate())
		{
			UeMoveComp.OnRotateStopCallback.Add((Action)OnRotateStop);
		}
	}

	private void OnRotateStop()
	{
		UKuroSceneItemMoveComponent? ueMoveComp = UeMoveComp;
		if (ueMoveComp != null)
		{
			ueMoveComp.OnRotateStopCallback.Remove((Action)OnRotateStop);
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemRotateStopped);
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
		return true;
	}
}
