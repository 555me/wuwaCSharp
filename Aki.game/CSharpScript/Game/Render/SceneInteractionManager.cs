using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneInteractionManager : IStaticVariableResetter
{
	public bool IsOnMobile;

	protected static SceneInteractionManager? Instanced;

	protected int UniqueLevelInstanceId;

	protected Dictionary<int, SceneInteractionLevel>? AllSceneInteractionInfos;

	protected List<int> TempCacheIds = new List<int>();

	protected Dictionary<AActor, int>? ActorMap;

	public PDA_InteractionPlayerConfig_C? MainPlayerConfig;

	protected List<SceneObjectWaterEffect>? WaterObjects;

	protected List<SceneObjectAirWallEffect>? AirWallObjects;

	protected Vector? TempVector;

	private int TickProcessId;

	private TimerHandle? TimerHandle;

	private const float ms2s = 1000f;

	private const float updateInternalScaleForRemote = 2f;

	static SceneInteractionManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static SceneInteractionManager Get()
	{
		return Instanced;
	}

	public static void Initialize()
	{
		if (Instanced == null)
		{
			Instanced = new SceneInteractionManager();
			Instanced.Init();
		}
	}

	public static void StaticTick(float delta)
	{
		float deltaSeconds = delta / 1000f;
		if (Instanced != null)
		{
			Instanced.Tick(deltaSeconds);
		}
	}

	protected void Init()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		IsOnMobile = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)GlobalData.World) == 0;
		UniqueLevelInstanceId = 1;
		AllSceneInteractionInfos = new Dictionary<int, SceneInteractionLevel>();
		TempCacheIds.Clear();
		ActorMap = new Dictionary<AActor, int>();
		TempVector = Vector.Create();
		WaterObjects = new List<SceneObjectWaterEffect>();
		AirWallObjects = new List<SceneObjectAirWallEffect>();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		LoadAssets();
	}

	private void UpdateInteractionConfigs()
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			EntityHandle? entityHandle = teamItem.EntityHandle;
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Owner);
			}
			if (obj is TsBaseCharacter tsBaseCharacter)
			{
				if (teamItem.IsControl())
				{
					tsBaseCharacter.CharRenderingComponent?.AddInteraction(MainPlayerConfig, teamItem.IsMyRole() ? 1f : 2f);
				}
				else
				{
					tsBaseCharacter.CharRenderingComponent?.RemoveInteraction();
				}
			}
		}
	}

	private void OnUpdateSceneTeam()
	{
		OnChangeRole(null, null);
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (TickProcessId == 0)
		{
			if (TimerHandle != null)
			{
				TimerHandle.Remove();
				TimerHandle = null;
			}
			TickProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)TickProcessUpdateInteraction);
		}
	}

	private void TickProcessUpdateInteraction(float delta)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		TickProcessId = 0;
		TimerHandle = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			UpdateInteractionConfigs();
		}), (Stat)null, (string)null);
	}

	protected void LoadAssets()
	{
		ResourceSystem.Instance.LoadAsync<PDA_InteractionPlayerConfig_C>("/Game/Aki/Render/Data/Interaction/DA_InteractionMainPlayerConfig.DA_InteractionMainPlayerConfig", (Action<PDA_InteractionPlayerConfig_C, string>)((PDA_InteractionPlayerConfig_C? result, string _) =>
		{
			MainPlayerConfig = result;
			OnChangeRole(null, null);
		}), 100, "js_undefined");
	}

	public int CreateSceneInteractionLevel(string inLevelName, Nullable initState, FVectorDouble location, FRotator rotation, Action? onLevelStreamingCompleteCallback, bool afterLoadVisible = true, bool isInitShow = false, int pbDataId = 0, int entityId = 0, Action? onLevelStreamingLoadedCompleteCallback = null)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		UWorld world = GlobalData.World;
		if (world == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)11, "错误，获取不到World", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		string text = inLevelName;
		if (inLevelName.Contains("."))
		{
			text = inLevelName.Split(".")[0];
		}
		int uniqueLevelInstanceId = UniqueLevelInstanceId;
		bool flag = false;
		string text2 = "KuroSceneInteraction_" + uniqueLevelInstanceId;
		ULevelStreamingDynamic val = ULevelStreamingDynamic.LoadLevelInstance((UObject)(object)world, text, FVectorDouble.op_Implicit(ref location), rotation, ref flag, text2, default(TSubclassOf<ULevelStreamingDynamic>));
		if (flag && val != null)
		{
			SceneInteractionLevel sceneInteractionLevel = new SceneInteractionLevel();
			sceneInteractionLevel.Init(val, text, location, rotation, uniqueLevelInstanceId, initState, onLevelStreamingCompleteCallback, afterLoadVisible, isInitShow, pbDataId, entityId, onLevelStreamingLoadedCompleteCallback);
			UniqueLevelInstanceId++;
			AllSceneInteractionInfos[uniqueLevelInstanceId] = sceneInteractionLevel;
			return uniqueLevelInstanceId;
		}
		return -1;
	}

	public void SetLevelStreamingPriority(int handleId, int priority)
	{
		if (AllSceneInteractionInfos != null && AllSceneInteractionInfos.TryGetValue(handleId, out SceneInteractionLevel value))
		{
			value.SetStreamingPriority(priority);
		}
	}

	public bool DestroySceneInteraction(int handleId)
	{
		SceneInteractionLevel sceneInteractionLevel = (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null);
		if (sceneInteractionLevel != null)
		{
			sceneInteractionLevel.Destroy();
			AllSceneInteractionInfos.Remove(handleId);
			IReadOnlyDictionary<string, AActor> allActor = sceneInteractionLevel.GetAllActor();
			if (allActor == null)
			{
				return true;
			}
			foreach (KeyValuePair<string, AActor> item in allActor)
			{
				AActor value = item.Value;
				if (value != null)
				{
					ActorMap.Remove(value);
				}
			}
			return true;
		}
		return false;
	}

	public bool SwitchSceneInteractionToState(int handleId, EKuroSceneInteractionState targetState, bool needTransition, bool force, bool jumpToEnd = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.SwitchToState(targetState, needTransition, force, jumpToEnd) ?? false;
	}

	public EKuroSceneInteractionState GetSceneInteractionCurrentState(int handleId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (EKuroSceneInteractionState)(((Nullable)((AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetCurrentState())) ?? 21);
	}

	public void PlaySceneInteractionEffect(int handleId, ESceneInteractionEffect effectKey)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PlaySceneEffect(effectKey);
	}

	public void EndSceneInteractionEffect(int handleId, ESceneInteractionEffect effectKey)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.EndSceneEffect(effectKey);
	}

	public void PlaySceneInteractionEndEffect(int handleId, ESceneInteractionEffect effectKey)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PlaySceneEndEffect(effectKey);
	}

	public void ChangeSceneInteractionPlayDirection(int handleId, bool bPlayBack)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.ChangePlayDirection(bPlayBack);
	}

	public bool IsSceneInteractionStreamingComplete(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.IsStreamingComplete() ?? false;
	}

	public void ToggleSceneInteractionVisible(int handleId, bool visible, bool needHidden = false, Action? onLevelStreamingShowOrHideCallback = null, string reason = "")
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.ToggleLevelVisible(visible, needHidden, onLevelStreamingShowOrHideCallback, reason);
	}

	public string? GetSceneInteractionLevelName(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.LevelName;
	}

	public AActor? GetSceneInteractionMainActor(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.MainActor;
	}

	public AActor? GetSceneInteractionActorByKey(int handleId, string key)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetActorByKey(key);
	}

	public IReadOnlyDictionary<string, AActor>? GetSceneInteractionAllKeyRefActors(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetAllActor();
	}

	public TArray<AActor>? GetRefSceneInteractionActorsByTag(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetRefActorsByTag(tag);
	}

	public TArray<AActor>? GetSceneInteractionAllActorsInLevel(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetAllActorsInLevel();
	}

	public Nullable GetActorOriginalRelTransform(int handleId, AActor actor)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetActorOriginalRelTransform(actor);
	}

	public void AttachToActor(int handleId, AActor parentActor)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.AttachToActor(parentActor);
	}

	public void SetCollisionActorsOwner(int handleId, AActor owner)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.SetCollisionActorsOwner(owner);
	}

	public void AttachChildActor(int handleId)
	{
		SceneInteractionLevel sceneInteractionLevel = (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null);
		if (sceneInteractionLevel == null)
		{
			return;
		}
		IReadOnlyDictionary<string, AActor> allActor = sceneInteractionLevel.GetAllActor();
		if (allActor == null)
		{
			return;
		}
		foreach (KeyValuePair<string, AActor> item in allActor)
		{
			AActor value = item.Value;
			if (value != null)
			{
				ActorMap[value] = handleId;
			}
		}
	}

	public void EmitActor(AActor actor, string seqName, string eventName)
	{
		if (actor == null)
		{
			return;
		}
		int key = (ActorMap.ContainsKey(actor) ? ActorMap[actor] : 0);
		SceneInteractionLevel sceneInteractionLevel = (AllSceneInteractionInfos.ContainsKey(key) ? AllSceneInteractionInfos[key] : null);
		if (sceneInteractionLevel == null)
		{
			return;
		}
		AActor attachActor = sceneInteractionLevel.GetAttachActor();
		if (attachActor != null)
		{
			EntityHandle entityByActor = ActorUtils.GetEntityByActor(attachActor);
			if (entityByActor != null)
			{
				EventSystem.Instance.EmitWithTarget(entityByActor, EEventName.SceneItemInteractionEvent, seqName, eventName);
			}
		}
	}

	public AActor? GetMainCollisionActor(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetMainCollisionActor();
	}

	public ASkeletalMeshActor? GetSceneInteractionSkeletalMeshActor(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetSkeletalMeshActor();
	}

	public Nullable GetPartCollisionActorTag(int handleId, AActor actor)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetPartCollisionActorTag(actor);
	}

	public int? GetPartCollisionActorsNum(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetPartCollisionActorsNum();
	}

	public AActor? GetPartCollisionActor(int handleId, int index)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetPartCollisionActor(index);
	}

	public TArray<AActor>? GetInteractionEffectHookActors(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetInteractionEffectHookActors();
	}

	public float? GetActiveTagSequencePlaybackProgress(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetActiveTagSequencePlaybackProgress(tag);
	}

	public void SetActiveTagSequencePlaybackProgress(int handleId, FGameplayTag tag, float progress)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.SetActiveTagSequencePlaybackProgress(tag, progress);
	}

	public double? GetActiveTagSequenceDurationTime(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetActiveTagSequenceDurationTime(tag);
	}

	public void SetActiveTagSequenceDurationTime(int handleId, FGameplayTag tag, float durationSecond)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.SetActiveTagSequenceDurationTime(tag, durationSecond);
	}

	public void PauseActiveTagSequence(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PauseActiveTagSequence(tag);
	}

	public void ResumeActiveTagSequence(int handleId, FGameplayTag tag, bool bReverseFromConfig = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.ResumeActiveTagSequence(tag, bReverseFromConfig);
	}

	public bool? GetIsActiveTagSequencePlayReverseFromConfig(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetIsActiveTagSequencePlayReverseFromConfig(tag);
	}

	public void PlayActiveTagSequenceTo(int handleId, FGameplayTag tag, float progress, bool bReverseFromConfig = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PlayActiveTagSequenceTo(tag, progress, bReverseFromConfig);
	}

	public void RegisterWaterEffectObject(SceneObjectWaterEffect objectParam)
	{
		WaterObjects.Add(objectParam);
		objectParam.AfterRegistered();
	}

	public void UnregisterWaterEffectObject(SceneObjectWaterEffect objectParam)
	{
		int num = WaterObjects.FindIndex((SceneObjectWaterEffect value) => value == objectParam);
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)26, "要移除的SceneObjectWaterEffect不存在队列中", default(ReadOnlySpan<(string, object)>));
			if (objectParam != null)
			{
				objectParam.BeforeUnregistered();
			}
		}
		else
		{
			objectParam.BeforeUnregistered();
			WaterObjects[num] = WaterObjects[WaterObjects.Count - 1];
			WaterObjects.RemoveAt(WaterObjects.Count - 1);
		}
	}

	public void RegisterAirWallEffectObject(SceneObjectAirWallEffect objectParam)
	{
		AirWallObjects.Add(objectParam);
		objectParam.AfterRegistered();
	}

	public void UnregisterAirWallEffectObject(SceneObjectAirWallEffect objectParam)
	{
		int num = AirWallObjects.FindIndex((SceneObjectAirWallEffect value) => value == objectParam);
		if (num == -1)
		{
			Log.Instance.Error((ELogModule)79, (ELogAuthor)32, "要移除的SceneObjectAirWallEffect不存在队列中", default(ReadOnlySpan<(string, object)>));
			if (objectParam != null)
			{
				objectParam.BeforeUnregistered();
			}
		}
		else
		{
			objectParam.BeforeUnregistered();
			AirWallObjects[num] = AirWallObjects[AirWallObjects.Count - 1];
			AirWallObjects.RemoveAt(AirWallObjects.Count - 1);
		}
	}

	public void PlayExtraEffectByTag(int handleId, FGameplayTag tag, bool jumpToEnd)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PlayExtraEffect(tag, jumpToEnd);
	}

	public void PlayKuroSkeletalMeshDestruction(int handleId, AActor actor, bool jumpToEnd = false)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.PlayKuroSkeletalMeshDestruction(actor, jumpToEnd);
	}

	public void StopExtraEffectByTag(int handleId, FGameplayTag tag)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.StopExtraEffect(tag);
	}

	public void UpdateHitInfo(int handleId, Vector pos, FVector dir)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.UpdateHitInfo(pos, dir);
	}

	public void UpdateRangeOverlapInfo(int handleId, bool isEnter, AActor otherActor)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.UpdateRangeOverlapInfo(isEnter, otherActor);
	}

	public void SetOverrideSeqBindActor(int handleId, AActor actorToBind, string? bindingName = null)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.SetOverrideSeqBindActor(actorToBind, bindingName);
	}

	public void UnsetOverrideSeqBindActor(int handleId, AActor actorToUnBind, string? bindingName = null)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.UnsetOverrideSeqBindActor(actorToUnBind, bindingName);
	}

	public TArray<AActor>? GetReceivingDecalsActors(int handleId)
	{
		return (AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.GetReceivingDecalsActors();
	}

	public void DisableInteractionLevel(int handleId)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.Disable();
	}

	public void EnableInteractionLevel(int handleId)
	{
		(AllSceneInteractionInfos.ContainsKey(handleId) ? AllSceneInteractionInfos[handleId] : null)?.Enable();
	}

	public void Tick(float deltaSeconds)
	{
		int i = 0;
		for (int count = WaterObjects.Count; i < count; i++)
		{
			WaterObjects[i].Update(deltaSeconds);
		}
		int j = 0;
		for (int count2 = AirWallObjects.Count; j < count2; j++)
		{
			AirWallObjects[j].Update(deltaSeconds);
		}
		TempCacheIds.Clear();
		foreach (int key in AllSceneInteractionInfos.Keys)
		{
			TempCacheIds.Add(key);
		}
		foreach (int tempCacheId in TempCacheIds)
		{
			SceneInteractionLevel sceneInteractionLevel = (AllSceneInteractionInfos.ContainsKey(tempCacheId) ? AllSceneInteractionInfos[tempCacheId] : null);
			if (sceneInteractionLevel != null && !sceneInteractionLevel.IsInfoDestroyed())
			{
				sceneInteractionLevel.Update(deltaSeconds);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Instanced = null;
	}
}
