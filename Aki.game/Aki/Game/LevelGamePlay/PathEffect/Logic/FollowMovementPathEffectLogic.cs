using System;
using Aki.Config;
using Aki.Game.LevelGamePlay.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.PathEffect.Logic;

public class FollowMovementPathEffectLogic : IPathEffectLogic, IPathEffectConnectionState
{
	private PathEffectTracker? _tracker;

	private Nullable _blockerEventTag;

	private bool _isListeningBlockerEvent;

	private Entity? _entity;

	private IFollowMovementPathEffectConfig? _config;

	private readonly Vector _sampleLocation = Vector.Create();

	private bool _isTrackingResumePoint;

	private int _trackId;

	private float _promptCooldown;

	private string? _promptKey;

	private bool _hasFloatPrompt;

	private bool _hasWarnedMissingSocket;

	public bool IsConnected => _tracker?.IsConnected ?? false;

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
		_entity = entity;
		_config = followMovementPathEffectConfig;
		_trackId = ((ObjectBase)entity).Id;
		_promptKey = $"PathEffect.Disconnect.{((ObjectBase)entity).Id}";
		UpdateSampleLocation(trackedActorComponent);
		_tracker = new PathEffectTracker();
		_tracker.Init(followMovementPathEffectConfig);
		if (!_tracker.StartEffect(trackedActorComponent.ActorLocationProxy, _sampleLocation))
		{
			Stop(entity);
			return false;
		}
		if (!followMovementPathEffectConfig.BlockerEventTag.HasValue)
		{
			return true;
		}
		_blockerEventTag = followMovementPathEffectConfig.BlockerEventTag;
		if (!_blockerEventTag.HasValue || !GameplayTagUtils.IsValidTag(_blockerEventTag))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Config BlockerEventTag", followMovementPathEffectConfig.BlockerEventTag);
			buffer[1] = ("BlockerEventTag", _blockerEventTag);
			instance.Error((ELogModule)346, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 碰撞回退Tag无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!_isListeningBlockerEvent)
		{
			EventSystem.Instance.Add<FGameplayTag>(EEventName.CheckClientEvent, OnCheckClientEvent);
			_isListeningBlockerEvent = true;
		}
		return true;
	}

	public void Tick(Entity entity, float deltaMilliseconds)
	{
		_promptCooldown = Math.Max(0f, _promptCooldown - deltaMilliseconds);
		if (_tracker != null)
		{
			BaseActorComponent trackedActorComponent = GetTrackedActorComponent(entity);
			if (trackedActorComponent == null)
			{
				StopResumeTrack();
				return;
			}
			UpdateSampleLocation(trackedActorComponent);
			_tracker.Tick(trackedActorComponent.ActorLocationProxy, _sampleLocation, deltaMilliseconds);
			RefreshResumeTrack();
		}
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
		IFollowMovementPathEffectConfig config = _config;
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
		Vector sampleLocation = _sampleLocation;
		FVectorDouble val4 = val3.ToUeVector(false);
		FVectorDouble val5 = val2.TransformPositionNoScale(ref val4);
		sampleLocation.FromUeVector(ref val5);
		if (num == 0)
		{
			Vector sampleLocation2 = _sampleLocation;
			sampleLocation2.Z -= (double)actorComponent.HalfHeight;
			if (!FNameUtil.IsNothing(followSocketName) && !_hasWarnedMissingSocket)
			{
				_hasWarnedMissingSocket = true;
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
		IFollowMovementPathEffectConfig? config = _config;
		if (config != null && config.EnableDisconnectTrack)
		{
			PathEffectTracker? tracker = _tracker;
			if (tracker != null && tracker.State == PathEffectCommonDefine.EPathEffectTrackerState.Suspended && _tracker.ResumeAnchorWorld != null)
			{
				if (!_isTrackingResumePoint)
				{
					TrackMarkViewConfig_Common markViewConfig = new TrackMarkViewConfig_Common(_config.DisconnectTrackMarkConfigId, isCustomIcon: false)
					{
						OnlyShowOffScreen = true,
						ScreenEdgeMarginRatio = _config.DisconnectTrackScreenEdgeMarginRatio,
						AutoHideTrack = false,
						TrackAutoCancelDistance = -1f
					};
					_isTrackingResumePoint = TrackController.Instance.StartTrack(new TrackData
					{
						TrackSource = ETrackSource.PathEffect,
						Id = _trackId,
						TrackTarget = new TTrackTarget_Vector(Vector.Create((IVector)(object)_tracker.ResumeAnchorWorld)),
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
		if (_isTrackingResumePoint)
		{
			TrackController.Instance.EndTrack(ETrackSource.PathEffect, _trackId);
			_isTrackingResumePoint = false;
		}
	}

	private void ShowDisconnectPrompt()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		string text = _config?.DisconnectPromptId;
		if (!(_promptCooldown > 0f) && !string.IsNullOrWhiteSpace(text))
		{
			_promptCooldown = 2000f;
			Nullable promptInfoByRawId = GenericPromptConfig.Instance.GetPromptInfoByRawId(text);
			if (!promptInfoByRawId.HasValue)
			{
				Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[FollowMovementPathEffectLogic] 断线通用提示配置不存在", new ReadOnlySpan<(string, object)>(("PromptId", (object)text)));
				return;
			}
			GenericPrompt value = promptInfoByRawId.Value;
			EPromptSubViewType typeId = (EPromptSubViewType)value.TypeId;
			_hasFloatPrompt = typeId == EPromptSubViewType.FloatLinePrompt;
			GenericPromptController instance = GenericPromptController.Instance;
			value = promptInfoByRawId.Value;
			TableTextArgNew mainTextObj = new TableTextArgNew(value.TipsText);
			string promptKey = _promptKey;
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
		if (_isListeningBlockerEvent)
		{
			EventSystem.Instance.Remove<FGameplayTag>(EEventName.CheckClientEvent, OnCheckClientEvent);
			_isListeningBlockerEvent = false;
		}
		_blockerEventTag = null;
		StopResumeTrack();
		if (_hasFloatPrompt && _promptKey != null)
		{
			GenericPromptModel.Instance.RemovePromptParamHubByKey(_promptKey);
		}
		_hasFloatPrompt = false;
		_promptKey = null;
		_promptCooldown = 0f;
		_hasWarnedMissingSocket = false;
		_tracker?.Dispose();
		_tracker = null;
		_entity = null;
		_config = null;
	}

	private void OnCheckClientEvent(FGameplayTag eventTag)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!_blockerEventTag.HasValue || GameplayTagExtensions.TagId(eventTag) != GameplayTagExtensions.TagId(_blockerEventTag.Value) || _tracker == null || _entity == null)
		{
			return;
		}
		BaseActorComponent trackedActorComponent = GetTrackedActorComponent(_entity);
		if (trackedActorComponent != null)
		{
			UpdateSampleLocation(trackedActorComponent);
			if (_tracker.Rollback(trackedActorComponent.ActorLocationProxy, _sampleLocation))
			{
				StopResumeTrack();
				ShowDisconnectPrompt();
			}
		}
	}
}
