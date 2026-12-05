using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class PerformanceComponent : EntityComponent
{
	private LevelTagComponent? LevelTagComponent;

	private BaseActorComponent? ActorComponent;

	private Dictionary<int, ESceneInteractionEffect>? SceneInteractionEffectMap;

	private int CurSceneInteractionLevelTagId;

	private int CurStaticMeshTagId;

	private int CurCommonEffectTagId;

	private int CommonEffect;

	private Nullable CommonEffectNiagaraComp;

	private Dictionary<int, int>? OwnEffectMap;

	private int LastChangeEffect;

	private Action<int>? OnChangeEffectFinished;

	private TTimerAction? OnChangeCommonEffectFinished;

	private TimerHandle? CommonEffectTimerId;

	private SModelConfig? ModelConfig;

	private bool IsSceneInteractionJumpToEnd;

	private int? ResTagId;

	private static readonly int ConcealedGameplayTagId = GameplayTagDefine.EGameplayTagId["物体.表现.隐匿"];

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public void SetIsSceneInteractionJumpToEnd(bool value)
	{
		IsSceneInteractionJumpToEnd = value;
	}

	protected override bool OnStart()
	{
		CommonEffectTimerId = null;
		LevelTagComponent = ((EntityComponent)this).Entity.CheckGetComponent<LevelTagComponent>();
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		ModelConfig = ActorComponent.CreatureData.GetModelConfig();
		IsSceneInteractionJumpToEnd = false;
		return true;
	}

	protected override void OnActivate()
	{
		if (ActorComponent.SkeletalMesh == null)
		{
			LoadAndChangeStaticMesh();
		}
		InitSceneInteractionLevel();
		SceneInteractionEffectMap = new Dictionary<int, ESceneInteractionEffect>();
		if (ActorComponent is SceneItemActorComponent sceneItemActorComponent && !sceneItemActorComponent.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		InitCommonEffect();
		if (CheckAndUpdateCommonEffectTag())
		{
			SetCommonEffectParam();
		}
		OwnEffectMap = new Dictionary<int, int>();
		InitOwnEffects();
		EventSystem.Instance.AddWithTarget<IReadOnlyList<int>, IReadOnlyList<int>>(((EntityComponent)this).Entity, EEventName.OnLevelTagChanged, CheckGameplayTagChange2);
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget<IReadOnlyList<int>, IReadOnlyList<int>>(((EntityComponent)this).Entity, EEventName.OnLevelTagChanged, CheckGameplayTagChange2))
		{
			EventSystem.Instance.RemoveWithTarget<IReadOnlyList<int>, IReadOnlyList<int>>(((EntityComponent)this).Entity, EEventName.OnLevelTagChanged, CheckGameplayTagChange2);
		}
		if (ActorComponent is SceneItemActorComponent && EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionLoadCompleted, OnSceneInteractionLoadCompleted);
		}
		return true;
	}

	protected override bool OnClear()
	{
		if (SceneInteractionEffectMap != null)
		{
			SceneInteractionEffectMap.Clear();
			SceneInteractionEffectMap = null;
		}
		DisposeCommonEffectTimer();
		OnChangeCommonEffectFinished = null;
		if (OwnEffectMap != null)
		{
			foreach (int value in OwnEffectMap.Values)
			{
				EffectSystem.Instance.StopEffectById(value, "[PerformanceComponent.OnClear 1]", immediately: true);
			}
			OwnEffectMap.Clear();
			OwnEffectMap = null;
		}
		if (CommonEffect != 0)
		{
			CommonEffectNiagaraComp = null;
			EffectSystem.Instance.StopEffectById(CommonEffect, "[PerformanceComponent.OnClear 2]", immediately: false);
			CommonEffect = 0;
		}
		if (LastChangeEffect != 0)
		{
			EffectSystem.Instance.RemoveFinishCallback(LastChangeEffect, OnChangeEffectFinished);
			EffectSystem.Instance.StopEffectById(LastChangeEffect, "[PerformanceComponent.OnClear 3]", immediately: true);
			LastChangeEffect = 0;
		}
		OnChangeEffectFinished = null;
		return true;
	}

	protected override void OnEnable()
	{
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null && entity.IsInit)
		{
			SetPerformanceVisible(ActorComponent.CreatureData.GetVisible());
		}
	}

	protected override void OnDisable(string reason)
	{
		SetPerformanceVisible(visible: false);
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		float timeScale = timeDilation * num;
		if (EffectSystem.Instance.IsValid(CommonEffect))
		{
			EffectSystem.Instance.SetTimeScale(CommonEffect, timeScale);
		}
		if (EffectSystem.Instance.IsValid(LastChangeEffect))
		{
			EffectSystem.Instance.SetTimeScale(LastChangeEffect, timeScale);
		}
		Dictionary<int, int>? ownEffectMap = OwnEffectMap;
		if (ownEffectMap == null || ownEffectMap.Count <= 0)
		{
			return;
		}
		foreach (int value in OwnEffectMap.Values)
		{
			if (EffectSystem.Instance.IsValid(value))
			{
				EffectSystem.Instance.SetTimeScale(value, timeScale);
			}
		}
	}

	private void CheckGameplayTagChange2(IReadOnlyList<int> added, IReadOnlyList<int> removed)
	{
		if (ActorComponent.SkeletalMesh == null)
		{
			LoadAndChangeStaticMesh();
		}
		if (CheckAndUpdateCommonEffectTag())
		{
			ChangeCommonEffectParam();
		}
		ChangeOwnEffects(added, removed);
		ChangeSceneInteractionLevel();
		ChangeSceneInteractionEffects(added, removed);
		ChangeSceneInteractionExtraEffects(added, removed);
		if (ActorComponent is SceneItemActorComponent sceneItemActorComponent)
		{
			sceneItemActorComponent.TryRefreshShowActor();
		}
	}

	private void InitSceneInteractionLevel()
	{
		UpdateSceneInteractionLevel(needInit: true);
	}

	private void ChangeSceneInteractionLevel()
	{
		UpdateSceneInteractionLevel(needInit: false);
	}

	private void UpdateSceneInteractionLevel(bool needInit)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		SceneItemStateComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (component != null && component.PerformanceStateControlledExternally)
		{
			return;
		}
		int? resTag = GetResTag<EKuroSceneInteractionState>(ModelConfig.场景交互物状态列表);
		if (resTag.HasValue)
		{
			if (resTag == CurSceneInteractionLevelTagId)
			{
				return;
			}
			CurSceneInteractionLevelTagId = resTag.Value;
		}
		else
		{
			int num = GameplayTagDefine.EGameplayTagId["物体.表现.初始状态"];
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(num);
			if (num == CurSceneInteractionLevelTagId || !ModelConfig.场景交互物状态列表.Contains(gameplayTagById.Value))
			{
				if (ActorComponent is SceneItemActorComponent sceneItemActorComponent && sceneItemActorComponent.GetSceneInteractionLevelHandleId() == -1)
				{
					sceneItemActorComponent.SetIsSceneInteractionLoadCompleted();
				}
				return;
			}
			CurSceneInteractionLevelTagId = num;
		}
		if (!(ActorComponent is SceneItemActorComponent sceneItemActorComponent2))
		{
			return;
		}
		Nullable val = null;
		if (CurSceneInteractionLevelTagId == GameplayTagDefine.EGameplayTagId["物体.表现.隐匿"])
		{
			val = (EKuroSceneInteractionState)20;
		}
		else
		{
			Nullable gameplayTagById2 = GameplayTagUtils.GetGameplayTagById(CurSceneInteractionLevelTagId);
			EKuroSceneInteractionState val2 = default;
			val = (EKuroSceneInteractionState)((!ModelConfig.场景交互物状态列表.TryGetValue(gameplayTagById2.Value, ref val2)) ? 21 : ((int)val2));
		}
		if (needInit)
		{
			bool isInitShow = false;
			if (CurSceneInteractionLevelTagId == GameplayTagDefine.EGameplayTagId["关卡.Common.表现.出生"])
			{
				isInitShow = true;
			}
			sceneItemActorComponent2.LoadSceneInteractionLevel(val.Value, isInitShow);
		}
		else
		{
			sceneItemActorComponent2.SwitchToState(val.Value, !IsSceneInteractionJumpToEnd, IsSceneInteractionJumpToEnd);
		}
	}

	private void InitSceneInteractionEffects()
	{
		if (LevelTagComponent == null)
		{
			return;
		}
		if (ActorComponent is SceneItemActorComponent sceneItemActorComponent && SceneInteractionEffectMap != null && SceneInteractionEffectMap.Count > 0)
		{
			foreach (ESceneInteractionEffect value in SceneInteractionEffectMap.Values)
			{
				sceneItemActorComponent?.EndSceneInteractionEffect(value);
				sceneItemActorComponent?.PlaySceneInteractionEndEffect(value);
			}
			SceneInteractionEffectMap?.Clear();
		}
		foreach (int tagId in LevelTagComponent.GetTagIds())
		{
			if (CheckAndAddSceneInteractionByTag(tagId))
			{
				break;
			}
		}
	}

	private void InitSceneInteractionExtraEffects()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (LevelTagComponent == null)
		{
			return;
		}
		foreach (int tagId in LevelTagComponent.GetTagIds())
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
			if (ActorComponent is SceneItemActorComponent sceneItemActorComponent && gameplayTagById.HasValue)
			{
				sceneItemActorComponent.PlayExtraEffect(gameplayTagById.Value);
			}
		}
	}

	private bool CheckAndAddSceneInteractionByTag(int tagId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (SceneInteractionEffectMap.ContainsKey(tagId))
		{
			return false;
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
		TEnumAsByte<ESceneInteractionEffect> val = default;
		if (!ModelConfig.场景交互物特效列表.TryGetValue(gameplayTagById.Value, ref val))
		{
			return false;
		}
		if (ActorComponent is SceneItemActorComponent sceneItemActorComponent)
		{
			sceneItemActorComponent.PlaySceneInteractionEffect(TEnumAsByte<ESceneInteractionEffect>.op_Implicit(val));
			SceneInteractionEffectMap.Add(tagId, TEnumAsByte<ESceneInteractionEffect>.op_Implicit(val));
			return true;
		}
		return false;
	}

	private void ChangeSceneInteractionEffects(IReadOnlyList<int> added, IReadOnlyList<int> removed)
	{
		foreach (int item in removed)
		{
			if (SceneInteractionEffectMap.ContainsKey(item))
			{
				ESceneInteractionEffect effectKey = SceneInteractionEffectMap[item];
				SceneInteractionEffectMap.Remove(item);
				if (ActorComponent is SceneItemActorComponent sceneItemActorComponent)
				{
					sceneItemActorComponent.EndSceneInteractionEffect(effectKey);
					sceneItemActorComponent.PlaySceneInteractionEndEffect(effectKey);
				}
			}
		}
		foreach (int item2 in added)
		{
			CheckAndAddSceneInteractionByTag(item2);
		}
	}

	private void ChangeSceneInteractionExtraEffects(IReadOnlyList<int> added, IReadOnlyList<int> removed)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in removed)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(item);
			if (ActorComponent is SceneItemActorComponent sceneItemActorComponent && gameplayTagById.HasValue)
			{
				sceneItemActorComponent.StopExtraEffect(gameplayTagById.Value);
			}
		}
		foreach (int item2 in added)
		{
			Nullable gameplayTagById2 = GameplayTagUtils.GetGameplayTagById(item2);
			if (ActorComponent is SceneItemActorComponent sceneItemActorComponent2 && gameplayTagById2.HasValue)
			{
				sceneItemActorComponent2.PlayExtraEffect(gameplayTagById2.Value, jumpToEnd: false);
			}
		}
	}

	public void LoadAndChangeStaticMesh()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComponent.SkeletalMesh != null)
		{
			return;
		}
		int? resTag = GetResTag<FSoftObjectPath>(ModelConfig.静态网格体列表);
		if (resTag.HasValue)
		{
			if (resTag == CurStaticMeshTagId)
			{
				return;
			}
			CurStaticMeshTagId = resTag.Value;
		}
		else
		{
			int num = GameplayTagDefine.EGameplayTagId["物体.表现.初始状态"];
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(num);
			if (num == CurStaticMeshTagId || !ModelConfig.静态网格体列表.Contains(gameplayTagById.Value) || (UnrealScriptStructProxy)(object)ModelConfig.静态网格体列表.Get(gameplayTagById.Value) == (UnrealScriptStructProxy)null)
			{
				return;
			}
			CurStaticMeshTagId = num;
		}
		if (ActorComponent is SceneItemActorComponent sceneItemActorComponent)
		{
			sceneItemActorComponent.LoadAndChangeStaticMesh(GameplayTagUtils.GetGameplayTagById(CurStaticMeshTagId).Value);
		}
	}

	private void InitCommonEffect()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["物体.表现.常驻特效"]);
		FSoftObjectPath val = default;
		if (ModelConfig.常驻特效列表.TryGetValue(gameplayTagById.Value, ref val) && !((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			CommonEffect = SpawnEffectByPath(((object)val.AssetPathName/*cast due to constrained. prefix*/).ToString(), "[PerformanceComponent.InitCommonEffect]", OnSpawnEffectByPathCompleted);
			if (EffectSystem.Instance.IsValid(CommonEffect))
			{
				EffectSystem.Instance.GetEffectActor(CommonEffect).K2_AttachToActor(ActorComponent.Owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
				bool visible = ActorComponent.CreatureData.GetVisible();
				SetEffectVisibleById(CommonEffect, visible);
			}
		}
	}

	private bool CheckAndUpdateCommonEffectTag()
	{
		if (CommonEffect == 0)
		{
			return false;
		}
		int? resTag = GetResTag<SNiagaraParam>(ModelConfig.通用特效常驻参数);
		if (resTag == CurCommonEffectTagId)
		{
			return false;
		}
		CurCommonEffectTagId = resTag.GetValueOrDefault();
		if (CurCommonEffectTagId == 0)
		{
			return false;
		}
		return true;
	}

	private void SetCommonEffectParam()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (CommonEffect != 0)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(CurCommonEffectTagId);
			SNiagaraParam sNiagaraParam = default;
			if (ModelConfig.通用特效常驻参数.TryGetValue(gameplayTagById.Value, ref sNiagaraParam) && !((UnrealScriptStructProxy)(object)sNiagaraParam == (UnrealScriptStructProxy)null))
			{
				SetCommonEffectByNiagaraParam(sNiagaraParam);
			}
		}
	}

	private void ChangeCommonEffectParam()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(CurCommonEffectTagId);
		SNiagaraParam sNiagaraParam = default;
		if (!ModelConfig.通用特效变化参数.TryGetValue(gameplayTagById.Value, ref sNiagaraParam))
		{
			return;
		}
		if ((UnrealScriptStructProxy)(object)sNiagaraParam == (UnrealScriptStructProxy)null)
		{
			SetCommonEffectParam();
			return;
		}
		if (sNiagaraParam.ManualLifeTime > 0f)
		{
			if (OnChangeCommonEffectFinished == null)
			{
				OnChangeCommonEffectFinished = (float delta) =>
				{
					SetCommonEffectParam();
				};
			}
			DisposeCommonEffectTimer();
			CommonEffectTimerId = TimerSystem.Instance.Loop(OnChangeCommonEffectFinished, (float)TimeUtil.Instance.SetTimeMillisecond(sNiagaraParam.ManualLifeTime), 1, 0f, (Stat)null, (string)null, true);
		}
		SetCommonEffectByNiagaraParam(sNiagaraParam);
	}

	private void InitOwnEffects()
	{
		if (LevelTagComponent == null)
		{
			return;
		}
		foreach (int tagId in LevelTagComponent.GetTagIds())
		{
			CheckAndAddOwnEffectByTag(tagId);
		}
	}

	private void CheckAndAddOwnEffectByTag(int tagId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (OwnEffectMap.ContainsKey(tagId))
		{
			return;
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
		FSoftObjectPath val = default;
		if (ModelConfig.常驻特效列表.TryGetValue(gameplayTagById.Value, ref val) && !((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			int num = SpawnEffectByPath(((object)val.AssetPathName/*cast due to constrained. prefix*/).ToString(), "[PerformanceComponent.CheckAndAddOwnEffectByTag]", null);
			if (num != 0)
			{
				OwnEffectMap.Add(tagId, num);
				bool visible = ActorComponent.CreatureData.GetVisible();
				SetEffectVisibleById(num, visible);
			}
		}
	}

	private void ChangeOwnEffects(IReadOnlyList<int> added, IReadOnlyList<int> removed)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in removed)
		{
			if (OwnEffectMap.ContainsKey(item))
			{
				int handle = OwnEffectMap[item];
				OwnEffectMap.Remove(item);
				EffectSystem.Instance.StopEffectById(handle, "[PerformanceComponent.ChangeOwnEffects]", immediately: true);
			}
		}
		int? num = null;
		FSoftObjectPath val = default;
		foreach (int item2 in added)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(item2);
			if (ModelConfig.变化特效列表.TryGetValue(gameplayTagById.Value, ref val))
			{
				if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
				{
					num = SpawnEffectByPath(((object)val.AssetPathName/*cast due to constrained. prefix*/).ToString(), "[PerformanceComponent.ChangeOwnEffects]", null);
				}
				else
				{
					CheckAndAddOwnEffectByTag(item2);
				}
			}
			else
			{
				CheckAndAddOwnEffectByTag(item2);
			}
		}
		if (!num.HasValue)
		{
			return;
		}
		if (OnChangeEffectFinished == null)
		{
			OnChangeEffectFinished = (int num2) =>
			{
				LastChangeEffect = 0;
				InitOwnEffects();
			};
		}
		EffectSystem.Instance.AddFinishCallback(LastChangeEffect, OnChangeEffectFinished);
		LastChangeEffect = num.Value;
	}

	private int? GetResTag<T>(TMap<FGameplayTag, T> map)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (LevelTagComponent.HasTag(ConcealedGameplayTagId))
		{
			return ConcealedGameplayTagId;
		}
		ResTagId = null;
		if (LevelTagComponent != null)
		{
			T val = default;
			foreach (int tagId in LevelTagComponent.GetTagIds())
			{
				if (tagId != ConcealedGameplayTagId && map.TryGetValue(GameplayTagUtils.GetGameplayTagById(tagId).Value, ref val) && val != null)
				{
					ResTagId = tagId;
					break;
				}
			}
		}
		return ResTagId;
	}

	private int SpawnEffectByPath(string? effectDataPath, string reason, Action<ELoadEffectResult, int>? callback)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(effectDataPath))
		{
			return 0;
		}
		if (ActorComponent == null)
		{
			return 0;
		}
		return EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComponent.ActorTransform), effectDataPath, reason, new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id), EEffectType.Scene, null, callback);
	}

	private void SetCommonEffectByNiagaraParam(SNiagaraParam niagaraParam)
	{
		EffectSystem.Instance.SetEffectDataByNiagaraParam(CommonEffect, niagaraParam, resetPassTime: true);
	}

	public bool ApplyNiagaraParameters(string key, FVector value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (CommonEffect == 0 || !CommonEffectNiagaraComp.HasValue)
		{
			return false;
		}
		CommonEffectNiagaraComp.Value.SetNiagaraVariableVec3(key, in value);
		return true;
	}

	public bool ApplyNiagaraParameters(string key, float value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (CommonEffect == 0 || !CommonEffectNiagaraComp.HasValue)
		{
			return false;
		}
		CommonEffectNiagaraComp.Value.SetNiagaraVariableFloat(key, value);
		return true;
	}

	private void DisposeCommonEffectTimer()
	{
		if (TimerSystem.Instance.Has(CommonEffectTimerId))
		{
			TimerSystem.Instance.Remove(CommonEffectTimerId);
		}
	}

	private void OnSceneInteractionLoadCompleted()
	{
		InitSceneInteractionEffects();
		InitSceneInteractionExtraEffects();
	}

	private void OnSpawnEffectByPathCompleted(ELoadEffectResult result, int handle)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (result != ELoadEffectResult.Success)
		{
			return;
		}
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null && ((ObjectBase)entity).Valid && EffectSystem.Instance.IsValid(handle))
		{
			CommonEffectNiagaraComp = EffectSystem.Instance.GetNiagaraComponent(handle);
			if (CommonEffectNiagaraComp.HasValue)
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnAddCommonEffect);
			}
		}
	}

	public void SetPerformanceVisible(bool visible)
	{
		SetEffectVisibleById(CommonEffect, visible);
		if (OwnEffectMap == null)
		{
			return;
		}
		foreach (int value in OwnEffectMap.Values)
		{
			SetEffectVisibleById(value, visible);
		}
	}

	private void SetEffectVisibleById(int handleId, bool visible)
	{
		if (EffectSystem.Instance.IsValid(handleId))
		{
			EffectSystem.Instance.SetEffectHidden(handleId, !visible, "PerformanceComponent");
			EffectSystem.Instance.SetTimeScale(handleId, visible ? 1 : 0);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PerformanceComponent performanceComponent = (PerformanceComponent)(object)componentTemplate;
		if (performanceComponent.LevelTagComponent == null)
		{
			LevelTagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LevelTagComponent), "LevelTagComponent"))
		{
			return false;
		}
		if (performanceComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (performanceComponent.SceneInteractionEffectMap == null)
		{
			SceneInteractionEffectMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneInteractionEffectMap), "SceneInteractionEffectMap"))
		{
			return false;
		}
		CurSceneInteractionLevelTagId = performanceComponent.CurSceneInteractionLevelTagId;
		CurStaticMeshTagId = performanceComponent.CurStaticMeshTagId;
		CurCommonEffectTagId = performanceComponent.CurCommonEffectTagId;
		CommonEffect = performanceComponent.CommonEffect;
		CommonEffectNiagaraComp = performanceComponent.CommonEffectNiagaraComp;
		if (performanceComponent.OwnEffectMap == null)
		{
			OwnEffectMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OwnEffectMap), "OwnEffectMap"))
		{
			return false;
		}
		LastChangeEffect = performanceComponent.LastChangeEffect;
		if (performanceComponent.OnChangeEffectFinished == null)
		{
			OnChangeEffectFinished = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnChangeEffectFinished), "OnChangeEffectFinished"))
		{
			return false;
		}
		if (performanceComponent.OnChangeCommonEffectFinished == null)
		{
			OnChangeCommonEffectFinished = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnChangeCommonEffectFinished), "OnChangeCommonEffectFinished"))
		{
			return false;
		}
		if (performanceComponent.CommonEffectTimerId == null)
		{
			CommonEffectTimerId = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommonEffectTimerId), "CommonEffectTimerId"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)performanceComponent.ModelConfig == (UnrealScriptStructProxy)null)
		{
			ModelConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ModelConfig), "ModelConfig"))
		{
			return false;
		}
		IsSceneInteractionJumpToEnd = performanceComponent.IsSceneInteractionJumpToEnd;
		ResTagId = performanceComponent.ResTagId;
		return true;
	}
}
