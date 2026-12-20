using System;
using Aki.Config;
using Aki.Game.LevelGamePlay.Common;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.PathEffect.Logic;

public class FollowMovementPathEffectLogic : IPathEffectLogic, IPathEffectConnectionState
{
	private PathEffectTracker? Tracker;

	private Nullable BlockerEventTag;

	private bool IsListeningBlockerEvent;

	private Entity? Entity;

	private IFollowMovementPathEffectConfig? Config;

	private readonly Vector SampleLocation = Vector.Create();

	private bool IsTrackingResumePoint;

	private int TrackId;

	private float PromptCooldown;

	private string? PromptKey;

	private bool HasFloatPrompt;

	private bool HasWarnedMissingSocket;

	private PD_CharacterControllerData_C? BlockerMaterialData;

	private CharRenderingComponent? BlockerMaterialRendering;

	private int BlockerMaterialHandle = -1;

	private PathEffectCommonDefine.EPathEffectTrackerState LastTrackerState;

	public bool IsConnected => Tracker?.IsConnected ?? false;

	public static void Prewarm(IFollowMovementPathEffectConfig config)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		GameplayEffectPrewarm instance = GameplayEffectPrewarm.Instance;
		instance.PreCreate(config.EffectPath);
		instance.PreCreate(config.ResumeEffectPath);
		instance.PreCreate(config.BlockerBurstEffectPath);
		instance.PreCreate(config.PickupEffectPath);
		if (!string.IsNullOrWhiteSpace(config.DisconnectPromptId))
		{
			Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(config.DisconnectPromptId);
			if (promptInfoByRawId.HasValue)
			{
				GenericPrompt valueOrDefault = promptInfoByRawId.GetValueOrDefault();
				ConfigMultiTextLang.GetLocalTextNew(valueOrDefault.TipsText, (string)null);
			}
		}
		PathEffectTracker.Prewarm(config);
	}

	public bool Start(Entity entity, IPathEffectLogicConfigBase config)
	{
		if (!(config is IFollowMovementPathEffectConfig followMovementPathEffectConfig))
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 配置逻辑类型不匹配", new ReadOnlySpan<(string, object)>(("LogicType", (object)config.LogicType)));
			return false;
		}
		BaseActorComponent trackedActorComponent = GetTrackedActorComponent(entity);
		if (trackedActorComponent == null)
		{
			return false;
		}
		Entity = entity;
		Config = followMovementPathEffectConfig;
		TrackId = ((ObjectBase)entity).Id;
		PromptKey = $"PathEffect.Disconnect.{((ObjectBase)entity).Id}";
		UpdateSampleLocation(trackedActorComponent);
		Tracker = new PathEffectTracker();
		Tracker.Init(followMovementPathEffectConfig);
		if (!Tracker.StartEffect(trackedActorComponent.ActorLocationProxy, SampleLocation))
		{
			Stop(entity);
			return false;
		}
		LastTrackerState = Tracker.State;
		LoadBlockerMaterial(followMovementPathEffectConfig);
		if (!followMovementPathEffectConfig.BlockerEventTag.HasValue)
		{
			return true;
		}
		BlockerEventTag = followMovementPathEffectConfig.BlockerEventTag;
		if (!BlockerEventTag.HasValue || !GameplayTagUtils.IsValidTag(BlockerEventTag))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Config BlockerEventTag", followMovementPathEffectConfig.BlockerEventTag);
			buffer[1] = ("BlockerEventTag", BlockerEventTag);
			instance.Error((ELogModule)346, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 碰撞回退Tag无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!IsListeningBlockerEvent)
		{
			EventSystem.Instance.Add<FGameplayTag>(EEventName.CheckClientEvent, OnCheckClientEvent);
			IsListeningBlockerEvent = true;
		}
		return true;
	}

	public void Tick(Entity entity, float deltaMilliseconds)
	{
		PromptCooldown = Math.Max(0f, PromptCooldown - deltaMilliseconds);
		if (Tracker != null)
		{
			BaseActorComponent trackedActorComponent = GetTrackedActorComponent(entity);
			if (trackedActorComponent == null)
			{
				StopResumeTrack();
				return;
			}
			UpdateSampleLocation(trackedActorComponent);
			Tracker.Tick(trackedActorComponent.ActorLocationProxy, SampleLocation, deltaMilliseconds);
			RefreshTrackerState(trackedActorComponent);
			RefreshResumeTrack();
		}
	}

	private void LoadBlockerMaterial(IFollowMovementPathEffectConfig config)
	{
		string path = config.BlockerMaterialPath;
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(path, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? asset, string _) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (Config == config && asset != null && ((UnrealObject)asset).IsValid())
			{
				if (asset.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Runtime) || asset.DataType == TEnumAsByte<ECharacterControllerType>.op_Implicit(ECharacterControllerType.Manual))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("BlockerMaterialPath", path);
					buffer[1] = ("DataType", asset.DataType);
					instance.Error((ELogModule)346, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 碰撞材质控制器须为有限时长（Timeline）类型，已忽略", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					BlockerMaterialData = asset;
				}
			}
		}), 100, "js_undefined");
	}

	private void RefreshTrackerState(BaseActorComponent actorComponent)
	{
		PathEffectCommonDefine.EPathEffectTrackerState state = Tracker.State;
		if (state != LastTrackerState)
		{
			LastTrackerState = state;
			if (state == PathEffectCommonDefine.EPathEffectTrackerState.Returning)
			{
				AddBlockerMaterial(actorComponent);
			}
		}
	}

	private void AddBlockerMaterial(BaseActorComponent actorComponent)
	{
		RemoveBlockerMaterial();
		CharRenderingComponent charRenderingComponent = (actorComponent as BaseCharacterComponent)?.Actor?.CharRenderingComponent;
		PD_CharacterControllerData_C? blockerMaterialData = BlockerMaterialData;
		if (blockerMaterialData != null && ((UnrealObject)blockerMaterialData).IsValid() && charRenderingComponent != null && ((UnrealObject)charRenderingComponent).IsValid())
		{
			BlockerMaterialHandle = charRenderingComponent.AddMaterialControllerData((UObject?)(object)BlockerMaterialData);
			BlockerMaterialRendering = charRenderingComponent;
		}
	}

	private void RemoveBlockerMaterial()
	{
		CharRenderingComponent? blockerMaterialRendering = BlockerMaterialRendering;
		if (blockerMaterialRendering != null && ((UnrealObject)blockerMaterialRendering).IsValid() && BlockerMaterialHandle != -1)
		{
			BlockerMaterialRendering.RemoveMaterialControllerDataWithEnding(BlockerMaterialHandle);
		}
		BlockerMaterialRendering = null;
		BlockerMaterialHandle = -1;
	}

	private void UpdateSampleLocation(BaseActorComponent actorComponent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		IFollowMovementPathEffectConfig config = Config;
		FName followSocketName = config.FollowSocketName;
		int num;
		FTransformDouble val;
		if (!FNameUtil.IsNothing(followSocketName))
		{
			USkeletalMeshComponent? skeletalMesh = actorComponent.SkeletalMesh;
			if (skeletalMesh == null)
			{
				num = 0;
			}
			else
			{
				num = (((USceneComponent)skeletalMesh).DoesSocketExist(followSocketName) ? 1 : 0);
				if (num != 0)
				{
					val = actorComponent.GetSocketTransform(followSocketName);
					goto IL_003e;
				}
			}
		}
		else
		{
			num = 0;
		}
		val = actorComponent.ActorTransform;
		goto IL_003e;
		IL_003e:
		FTransformDouble val2 = val;
		Vector val3 = config.FollowSocketOffset ?? Vector.ZeroVectorProxy;
		Vector sampleLocation = SampleLocation;
		FVectorDouble val4 = val3.ToUeVector(false);
		FVectorDouble val5 = val2.TransformPositionNoScale(ref val4);
		sampleLocation.FromUeVector(ref val5);
		if (num == 0)
		{
			Vector sampleLocation2 = SampleLocation;
			sampleLocation2.Z -= (double)actorComponent.HalfHeight;
			if (!FNameUtil.IsNothing(followSocketName) && !HasWarnedMissingSocket)
			{
				HasWarnedMissingSocket = true;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SocketName", followSocketName);
				buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)actorComponent).Entity).Id);
				instance.Warn((ELogModule)109, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 采样挂点不存在，回退到角色脚下", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void RefreshResumeTrack()
	{
		IFollowMovementPathEffectConfig? config = Config;
		if (config != null && config.EnableDisconnectTrack)
		{
			PathEffectTracker? tracker = Tracker;
			if (tracker != null && tracker.State == PathEffectCommonDefine.EPathEffectTrackerState.Suspended && Tracker.ResumeAnchorWorld != null)
			{
				if (!IsTrackingResumePoint)
				{
					TrackMarkViewConfig_Common markViewConfig = new TrackMarkViewConfig_Common(Config.DisconnectTrackMarkConfigId, isCustomIcon: false)
					{
						OnlyShowOffScreen = true,
						ScreenEdgeMarginRatio = Config.DisconnectTrackScreenEdgeMarginRatio,
						AutoHideTrack = false,
						TrackAutoCancelDistance = -1f
					};
					IsTrackingResumePoint = TrackController.Instance.StartTrack(new TrackData
					{
						TrackSource = ETrackSource.PathEffect,
						Id = TrackId,
						TrackTarget = new TTrackTarget_Vector(Vector.Create((IVector)(object)Tracker.ResumeAnchorWorld)),
						TrackHudEnable = true,
						TrackHideDis = -1f,
						ShowGroupId = 0,
						MarkViewConfig = markViewConfig
					}, isSubTrack: false);
				}
				return;
			}
		}
		StopResumeTrack();
	}

	private void StopResumeTrack()
	{
		if (IsTrackingResumePoint)
		{
			TrackController.Instance.EndTrack(ETrackSource.PathEffect, TrackId);
			IsTrackingResumePoint = false;
		}
	}

	private void ShowDisconnectPrompt()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		string text = Config?.DisconnectPromptId;
		if (!(PromptCooldown > 0f) && !string.IsNullOrWhiteSpace(text))
		{
			PromptCooldown = 2000f;
			Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(text);
			if (!promptInfoByRawId.HasValue)
			{
				Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 断线通用提示配置不存在", new ReadOnlySpan<(string, object)>(("PromptId", (object)text)));
				return;
			}
			GenericPrompt value = promptInfoByRawId.Value;
			EPromptSubViewType typeId = (EPromptSubViewType)value.TypeId;
			HasFloatPrompt = typeId == EPromptSubViewType.FloatLinePrompt;
			GenericPromptController instance = GenericPromptController.Instance;
			value = promptInfoByRawId.Value;
			TableTextArgNew mainTextObj = new TableTextArgNew(value.TipsText);
			string promptKey = PromptKey;
			instance.ShowPromptByItsType<object>(typeId, mainTextObj, null, null, null, null, null, null, null, inPlot: false, promptKey);
		}
	}

	private static BaseActorComponent? GetTrackedActorComponent(Entity entity)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			return component;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
		{
			component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		}
		return component;
	}

	public void Stop(Entity entity)
	{
		if (IsListeningBlockerEvent)
		{
			EventSystem.Instance.Remove<FGameplayTag>(EEventName.CheckClientEvent, OnCheckClientEvent);
			IsListeningBlockerEvent = false;
		}
		BlockerEventTag = null;
		StopResumeTrack();
		if (HasFloatPrompt && PromptKey != null)
		{
			GenericPromptModel.Instance.RemovePromptParamHubByKey(PromptKey);
		}
		HasFloatPrompt = false;
		PromptKey = null;
		PromptCooldown = 0f;
		HasWarnedMissingSocket = false;
		RemoveBlockerMaterial();
		BlockerMaterialData = null;
		LastTrackerState = PathEffectCommonDefine.EPathEffectTrackerState.Following;
		Tracker?.Dispose();
		Tracker = null;
		Entity = null;
		Config = null;
	}

	private void OnCheckClientEvent(FGameplayTag eventTag)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!BlockerEventTag.HasValue || GameplayTagExtensions.TagId(eventTag) != GameplayTagExtensions.TagId(BlockerEventTag.Value) || Tracker == null || Entity == null)
		{
			return;
		}
		BaseActorComponent trackedActorComponent = GetTrackedActorComponent(Entity);
		if (trackedActorComponent != null)
		{
			UpdateSampleLocation(trackedActorComponent);
			if (Tracker.Rollback(trackedActorComponent.ActorLocationProxy, SampleLocation))
			{
				RefreshTrackerState(trackedActorComponent);
				StopResumeTrack();
				ShowDisconnectPrompt();
			}
		}
	}
}
