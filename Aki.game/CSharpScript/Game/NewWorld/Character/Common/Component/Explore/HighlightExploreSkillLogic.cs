using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class HighlightExploreSkillLogic
{
	private const string DEFAULT_HIGHLIGHT_TAG = "角色.Common.技能通用标识.探索技能高亮";

	private const string QUEUE_TIMER_REASON = "HighlightExploreSkillLogic.QueueTimer";

	private const int QUEUE_HEAD_INDEX = 0;

	private const int INVALID_TARGET_CONFIG_ID = 0;

	private const int MAX_REQUEST_COUNT = 64;

	private const long INVALID_REQUEST_ID = 0L;

	private const long MIN_DURATION_MILLISECONDS = 1L;

	private const long PERMANENT_DURATION_MILLISECONDS = -1L;

	private const double INVALID_TIMER_TIME = -1.0;

	private readonly List<ExploreHighlightRequest> Requests = new List<ExploreHighlightRequest>();

	private long NextRequestId;

	private bool IsHighlightPresentationVisible;

	private bool IsQueueMonitoring;

	private bool IsHandlingSelectedTargetChange;

	private TimerHandle? QueueTimerHandle;

	private double QueueTimerWakeTime = -1.0;

	private BaseTagComponent? TagComponent;

	private BaseExploreComponent? ExploreComponent;

	public bool IsInitializedFor(BaseExploreComponent exploreComponent)
	{
		return ExploreComponent == exploreComponent;
	}

	public void Init(BaseExploreComponent exploreComponent)
	{
		Log instance = Log.Instance;
		string text = exploreComponent.LogKey + "高亮模块初始化";
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)exploreComponent).Entity).Id);
		buffer[1] = ("RequestCount", Requests.Count);
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		if (IsHighlightPresentationVisible && ExploreComponent != null && ExploreComponent != exploreComponent)
		{
			ExploreComponent.OnLevelEventHighlightSkillUpdate(enabled: false);
		}
		ExploreComponent = exploreComponent;
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (activeHeadRequest.HasValue)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent != null && tagComponent.HasTag(activeHeadRequest.Value.HighlightTagId))
			{
				TagComponent.RemoveTag(activeHeadRequest.Value.HighlightTagId);
				exploreComponent.TagComponent?.AddTag(activeHeadRequest.Value.HighlightTagId);
			}
		}
		TagComponent = exploreComponent.TagComponent;
		if (IsHighlightPresentationVisible)
		{
			exploreComponent.OnLevelEventHighlightSkillUpdate(enabled: true);
		}
		HandleRequestTimeouts();
		ScheduleQueueTimer();
	}

	public void Dispose()
	{
		Log instance = Log.Instance;
		string text = ExploreComponent?.LogKey + "高亮模块清理";
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		BaseExploreComponent? exploreComponent = ExploreComponent;
		reference = ("EntityId", (exploreComponent != null) ? new int?(((ObjectBase)((EntityComponent)exploreComponent).Entity).Id) : ((int?)null));
		buffer[1] = ("RequestCount", Requests.Count);
		instance.Info((ELogModule)29, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
		CancelAllExploreHighlightRequests();
		ExploreComponent = null;
		TagComponent = null;
	}

	public int GetHighlightSkillId()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (!activeHeadRequest.HasValue)
		{
			return 0;
		}
		SVisionData visionData = PhantomUtil.GetVisionData(activeHeadRequest.Value.GetExploreToolId());
		Nullable val = visionData?.类型;
		TEnumAsByte<EVisionType> val2 = TEnumAsByte<EVisionType>.op_Implicit(EVisionType.探索);
		if (val.HasValue && val.GetValueOrDefault() == val2)
		{
			return visionData.技能ID;
		}
		return 0;
	}

	public int GetHighlightExploreToolId()
	{
		return GetActiveHeadRequest()?.GetExploreToolId() ?? 0;
	}

	public int GetHighlightTagId()
	{
		return GetActiveHeadRequest()?.HighlightTagId ?? 0;
	}

	public ExploreHighlightRequestHandle RequestExploreSkillHighlight(ExploreHighlightRequestSourceContext sourceContext, int exploreToolId, float durationSeconds, bool needRevertSkill, string? highlightTagName = null, bool completeAfterSkillUse = true)
	{
		switch (exploreToolId)
		{
		case 3001:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "道具装配高亮必须使用RequestExploreItemHighlight", new ReadOnlySpan<(string, object)>(("ExploreToolId", (object)exploreToolId)));
			return ExploreHighlightRequestHandle.Invalid;
		case 1013:
			if (GameModeModel.Instance.IsMulti)
			{
				return ExploreHighlightRequestHandle.Invalid;
			}
			break;
		}
		return SubmitHighlightRequest(sourceContext, EExploreHighlightTargetType.ExploreSkill, exploreToolId, durationSeconds, needRevertSkill, highlightTagName, completeAfterSkillUse, showEquipTips: false);
	}

	public ExploreHighlightRequestHandle RequestExploreItemHighlight(ExploreHighlightRequestSourceContext sourceContext, int itemId, float durationSeconds, bool needRevertSkill, string? highlightTagName = null, bool completeAfterSkillUse = true, bool showEquipTips = false)
	{
		return SubmitHighlightRequest(sourceContext, EExploreHighlightTargetType.Item, itemId, durationSeconds, needRevertSkill, highlightTagName, completeAfterSkillUse, showEquipTips);
	}

	private ExploreHighlightRequestHandle SubmitHighlightRequest(ExploreHighlightRequestSourceContext sourceContext, EExploreHighlightTargetType targetType, int targetConfigId, float durationSeconds, bool needRevertSkill, string? highlightTagName, bool completeAfterSkillUse, bool showEquipTips)
	{
		if (!TryBuildRequestData(sourceContext, targetType, targetConfigId, durationSeconds, needRevertSkill, highlightTagName, completeAfterSkillUse, showEquipTips, out var request))
		{
			return ExploreHighlightRequestHandle.Invalid;
		}
		HandleRequestTimeouts();
		int num = FindDuplicateRequestIndex(in request);
		if (num >= 0)
		{
			return RefreshDuplicateRequest(num);
		}
		if (Requests.Count >= 64)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MaxRequestCount", 64);
			buffer[1] = ("TargetType", request.TargetType);
			buffer[2] = ("TargetConfigId", request.TargetConfigId);
			instance.Error((ELogModule)122, (ELogAuthor)80, "探索技能高亮请求队列已满", (ReadOnlySpan<(string, object)>)buffer);
			return ExploreHighlightRequestHandle.Invalid;
		}
		return EnqueueNewRequest(request);
	}

	private static bool TryBuildRequestData(ExploreHighlightRequestSourceContext sourceContext, EExploreHighlightTargetType targetType, int targetConfigId, float durationSeconds, bool needRevertSkill, string? highlightTagName, bool completeAfterSkillUse, bool showEquipTips, out ExploreHighlightRequest request)
	{
		request = default;
		if (targetConfigId <= 0)
		{
			return false;
		}
		int tagIdByName = GameplayTagUtils.GetTagIdByName(highlightTagName ?? "角色.Common.技能通用标识.探索技能高亮");
		if (tagIdByName == 0)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)80, "高亮探索技能对应Tag未注册,请检查", new ReadOnlySpan<(string, object)>(("TagName", (object)highlightTagName)));
			return false;
		}
		int num = ((targetType == EExploreHighlightTargetType.Item) ? 3001 : targetConfigId);
		if (!RouletteModel.Instance.GetCurrentExploreRouletteListData().IsExploreSkillIdAllowEquip(num))
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)80, "尝试高亮的探索技能禁止在当前轮盘类型装配", new ReadOnlySpan<(string, object)>(("ExploreToolId", (object)num)));
			return false;
		}
		long durationMilliseconds = NormalizeDurationMilliseconds(durationSeconds);
		request = new ExploreHighlightRequest
		{
			SourceContext = sourceContext,
			TargetType = targetType,
			TargetConfigId = targetConfigId,
			HighlightTagId = tagIdByName,
			DurationMilliseconds = durationMilliseconds,
			ExpireTimeMilliseconds = CalculateExpireTime(durationMilliseconds),
			NeedRevertSkill = needRevertSkill,
			CompleteAfterSkillUse = completeAfterSkillUse,
			ShowEquipTips = showEquipTips,
			State = EExploreHighlightRequestState.Waiting
		};
		return true;
	}

	private ExploreHighlightRequestHandle RefreshDuplicateRequest(int requestIndex)
	{
		ExploreHighlightRequest exploreHighlightRequest = Requests[requestIndex];
		exploreHighlightRequest.ExpireTimeMilliseconds = CalculateExpireTime(exploreHighlightRequest.DurationMilliseconds);
		if (exploreHighlightRequest.State == EExploreHighlightRequestState.Active)
		{
			Requests[requestIndex] = exploreHighlightRequest;
		}
		else
		{
			Requests.RemoveAt(requestIndex);
			if (HasActiveHead())
			{
				Requests.Add(exploreHighlightRequest);
			}
			else
			{
				exploreHighlightRequest.State = EExploreHighlightRequestState.Waiting;
				Requests.Insert(0, exploreHighlightRequest);
				AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.WaitingOnly);
			}
		}
		ScheduleQueueTimer();
		return new ExploreHighlightRequestHandle(exploreHighlightRequest.RequestId);
	}

	private ExploreHighlightRequestHandle EnqueueNewRequest(ExploreHighlightRequest request)
	{
		request.RequestId = GenerateRequestId();
		if (HasActiveHead())
		{
			Requests.Add(request);
		}
		else
		{
			Requests.Insert(0, request);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("RequestId", request.RequestId);
		buffer[1] = ("SourceType", request.SourceContext.SourceType);
		buffer[2] = ("SourceId", request.SourceContext.SourceId);
		buffer[3] = ("TargetType", request.TargetType);
		buffer[4] = ("TargetConfigId", request.TargetConfigId);
		buffer[5] = ("RequestCount", Requests.Count);
		instance.Info((ELogModule)122, (ELogAuthor)80, "探索技能高亮请求入队", (ReadOnlySpan<(string, object)>)buffer);
		AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.WaitingOnly);
		ScheduleQueueTimer();
		return new ExploreHighlightRequestHandle(request.RequestId);
	}

	private static long NormalizeDurationMilliseconds(float durationSeconds)
	{
		if (durationSeconds <= 0f)
		{
			return -1L;
		}
		return Math.Max(1L, (long)Math.Round(durationSeconds * (float)TimeUtil.Instance.InverseMillisecond));
	}

	private static double CalculateExpireTime(long durationMilliseconds)
	{
		if (durationMilliseconds >= 0)
		{
			return TimerSystem.Instance.Now + (double)durationMilliseconds;
		}
		return -1.0;
	}

	private long GenerateRequestId()
	{
		do
		{
			NextRequestId++;
			if (NextRequestId <= 0)
			{
				NextRequestId = 1L;
			}
		}
		while (ContainsRequestId(NextRequestId));
		return NextRequestId;
	}

	private bool ContainsRequestId(long requestId)
	{
		for (int i = 0; i < Requests.Count; i++)
		{
			if (Requests[i].RequestId == requestId)
			{
				return true;
			}
		}
		return false;
	}

	private int FindDuplicateRequestIndex(in ExploreHighlightRequest request)
	{
		for (int i = 0; i < Requests.Count; i++)
		{
			if (HasSameRequestParameters(Requests[i], in request))
			{
				return i;
			}
		}
		return -1;
	}

	private static bool HasSameRequestParameters(in ExploreHighlightRequest left, in ExploreHighlightRequest right)
	{
		if (left.TargetType == right.TargetType && left.SourceContext == right.SourceContext && left.TargetConfigId == right.TargetConfigId && left.HighlightTagId == right.HighlightTagId && left.DurationMilliseconds == right.DurationMilliseconds && left.NeedRevertSkill == right.NeedRevertSkill && left.CompleteAfterSkillUse == right.CompleteAfterSkillUse)
		{
			return left.ShowEquipTips == right.ShowEquipTips;
		}
		return false;
	}

	public bool CancelExploreHighlightRequest(ExploreHighlightRequestHandle requestHandle)
	{
		if (!requestHandle.IsValid)
		{
			return false;
		}
		for (int i = 0; i < Requests.Count; i++)
		{
			if (Requests[i].RequestId == requestHandle.RequestId)
			{
				if (i == 0 && Requests[i].State == EExploreHighlightRequestState.Active)
				{
					CompleteActiveHeadRequest(EExploreHighlightRemoveReason.Cancelled);
				}
				else
				{
					bool flag = i == 0;
					ExploreHighlightRequest request = Requests[i];
					Requests.RemoveAt(i);
					LogRequestRemoved(in request, EExploreHighlightRemoveReason.Cancelled);
					AdvanceQueueFromHead(flag ? EExploreHighlightQueueAdvanceMode.IncludeSuspended : EExploreHighlightQueueAdvanceMode.WaitingOnly);
				}
				ScheduleQueueTimer();
				return true;
			}
		}
		return false;
	}

	public int CancelExploreSkillHighlightRequests(int exploreToolId)
	{
		return CancelRequestsByTarget(EExploreHighlightTargetType.ExploreSkill, exploreToolId);
	}

	public int CancelExploreItemHighlightRequests(int? itemId = null)
	{
		return CancelRequestsByTarget(EExploreHighlightTargetType.Item, itemId);
	}

	public void CancelAllExploreHighlightRequests()
	{
		if (Requests.Count == 0)
		{
			StopQueueTimer();
			StopQueueRuntime();
			return;
		}
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (activeHeadRequest.HasValue)
		{
			DetachActiveHeadRequestEffects(activeHeadRequest.Value);
			RestoreSkillAfterQueueStopped(activeHeadRequest.Value);
		}
		Requests.Clear();
		StopQueueTimer();
		StopQueueRuntime();
	}

	private int CancelRequestsByTarget(EExploreHighlightTargetType targetType, int? targetConfigId)
	{
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		for (int num2 = Requests.Count - 1; num2 >= 0; num2--)
		{
			ExploreHighlightRequest exploreHighlightRequest = Requests[num2];
			if (exploreHighlightRequest.TargetType == targetType && (!targetConfigId.HasValue || exploreHighlightRequest.TargetConfigId == targetConfigId.Value))
			{
				num++;
				if (num2 == 0 && exploreHighlightRequest.State == EExploreHighlightRequestState.Active)
				{
					flag = true;
				}
				else
				{
					flag2 |= num2 == 0;
					Requests.RemoveAt(num2);
				}
			}
		}
		if (flag)
		{
			CompleteActiveHeadRequest(EExploreHighlightRemoveReason.CancelledByTarget);
		}
		else if (flag2)
		{
			AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.IncludeSuspended);
		}
		else
		{
			AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.WaitingOnly);
		}
		ScheduleQueueTimer();
		return num;
	}

	private bool HasActiveHead()
	{
		if (Requests.Count > 0)
		{
			return Requests[0].State == EExploreHighlightRequestState.Active;
		}
		return false;
	}

	private ExploreHighlightRequest? GetActiveHeadRequest()
	{
		if (!HasActiveHead())
		{
			return null;
		}
		return Requests[0];
	}

	private void MoveRequestToHead(int requestIndex)
	{
		if (requestIndex != 0)
		{
			ExploreHighlightRequest item = Requests[requestIndex];
			Requests.RemoveAt(requestIndex);
			Requests.Insert(0, item);
		}
	}

	private void CompleteActiveHeadRequest(EExploreHighlightRemoveReason reason)
	{
		if (Requests.Count != 0 && Requests[0].State == EExploreHighlightRequestState.Active)
		{
			ExploreHighlightRequest request = Requests[0];
			DetachActiveHeadRequestEffects(in request);
			Requests.RemoveAt(0);
			LogRequestRemoved(in request, reason);
			RemoveExpiredInactiveRequests(TimerSystem.Instance.Now);
			if (!AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.IncludeSuspended))
			{
				RestoreSkillAfterQueueStopped(in request);
				StopQueueRuntime();
			}
		}
	}

	private void HandleRequestTimeouts()
	{
		double now = TimerSystem.Instance.Now;
		if (HasActiveHead() && IsExpired(Requests[0], now))
		{
			CompleteActiveHeadRequest(EExploreHighlightRemoveReason.Timeout);
		}
		if (RemoveExpiredInactiveRequests(now))
		{
			AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.IncludeSuspended);
		}
		else
		{
			AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.WaitingOnly);
		}
	}

	private bool RemoveExpiredInactiveRequests(double now)
	{
		bool flag = false;
		for (int num = Requests.Count - 1; num >= 0; num--)
		{
			ExploreHighlightRequest request = Requests[num];
			if (request.State != EExploreHighlightRequestState.Active && IsExpired(in request, now))
			{
				flag |= num == 0;
				Requests.RemoveAt(num);
				LogRequestRemoved(in request, EExploreHighlightRemoveReason.Timeout);
			}
		}
		return flag;
	}

	private static bool IsExpired(in ExploreHighlightRequest request, double now)
	{
		if (!request.IsPermanent)
		{
			return request.ExpireTimeMilliseconds <= now;
		}
		return false;
	}

	private bool AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode mode)
	{
		if (ExploreComponent == null)
		{
			return false;
		}
		if (Requests.Count == 0)
		{
			StopQueueRuntime();
			return false;
		}
		if (Requests[0].State == EExploreHighlightRequestState.Active)
		{
			return true;
		}
		if (mode == EExploreHighlightQueueAdvanceMode.WaitingOnly && Requests[0].State == EExploreHighlightRequestState.Suspended)
		{
			return false;
		}
		double now = TimerSystem.Instance.Now;
		while (Requests.Count > 0)
		{
			ExploreHighlightRequest request = Requests[0];
			if (IsExpired(in request, now))
			{
				Requests.RemoveAt(0);
				LogRequestRemoved(in request, EExploreHighlightRemoveReason.Timeout);
				continue;
			}
			if (TryActivateHeadRequest(ref request))
			{
				Requests[0] = request;
				return true;
			}
			Requests.RemoveAt(0);
			LogRequestRemoved(in request, EExploreHighlightRemoveReason.ActivationFailed);
		}
		StopQueueRuntime();
		return false;
	}

	private void HandleSelectedTargetChanged()
	{
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (!activeHeadRequest.HasValue)
		{
			if (TryPromoteSelectedTargetRequestToHead())
			{
				AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.IncludeSuspended);
			}
			return;
		}
		ExploreHighlightRequest request = activeHeadRequest.Value;
		if (IsRequestTargetCurrentlySelected(in request))
		{
			TryAddTag(request.HighlightTagId);
			return;
		}
		SuspendActiveHeadRequest();
		if (TryPromoteSelectedTargetRequestToHead())
		{
			AdvanceQueueFromHead(EExploreHighlightQueueAdvanceMode.IncludeSuspended);
		}
	}

	private void SuspendActiveHeadRequest()
	{
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (activeHeadRequest.HasValue)
		{
			ExploreHighlightRequest request = activeHeadRequest.Value;
			DetachActiveHeadRequestEffects(in request);
			if (request.SkillStateApplied && request.NeedRevertSkill)
			{
				CharacterExploreModel.Instance.ResetExplodeSkillId(EExploreSkillLayer.LevelEvent, "SuspendActiveExploreHighlightRequest");
			}
			request.State = EExploreHighlightRequestState.Suspended;
			request.SkillStateApplied = false;
			Requests[0] = request;
			HideHighlightPresentation();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("RequestId", request.RequestId);
			buffer[1] = ("SourceType", request.SourceContext.SourceType);
			buffer[2] = ("SourceId", request.SourceContext.SourceId);
			buffer[3] = ("TargetType", request.TargetType);
			buffer[4] = ("TargetConfigId", request.TargetConfigId);
			instance.Info((ELogModule)122, (ELogAuthor)105, "探索技能高亮请求暂时搁置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private bool TryPromoteSelectedTargetRequestToHead()
	{
		double now = TimerSystem.Instance.Now;
		for (int i = 0; i < Requests.Count; i++)
		{
			ExploreHighlightRequest request = Requests[i];
			if (request.State != EExploreHighlightRequestState.Active && !IsExpired(in request, now) && IsRequestTargetCurrentlySelected(in request))
			{
				if (i != 0)
				{
					MoveRequestToHead(i);
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("RequestId", request.RequestId);
				buffer[1] = ("SourceType", request.SourceContext.SourceType);
				buffer[2] = ("SourceId", request.SourceContext.SourceId);
				buffer[3] = ("TargetType", request.TargetType);
				buffer[4] = ("TargetConfigId", request.TargetConfigId);
				buffer[5] = ("OriginalIndex", i);
				instance.Info((ELogModule)122, (ELogAuthor)105, "玩家切换到队列目标, 提升高亮请求", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
		}
		return false;
	}

	private static bool IsRequestTargetCurrentlySelected(in ExploreHighlightRequest request)
	{
		if (RouletteModel.Instance.CurrentExploreSkillId != request.GetExploreToolId())
		{
			return false;
		}
		if (request.TargetType == EExploreHighlightTargetType.Item)
		{
			return RouletteModel.Instance.CurrentEquipItemId == request.TargetConfigId;
		}
		return true;
	}

	private bool TryActivateHeadRequest(ref ExploreHighlightRequest request)
	{
		if (!CanApplyHeadRequest(in request))
		{
			return false;
		}
		request.State = EExploreHighlightRequestState.Active;
		Requests[0] = request;
		if (!TryApplyHeadRequestSkill(ref request))
		{
			request.State = EExploreHighlightRequestState.Waiting;
			Requests[0] = request;
			return false;
		}
		AttachActiveHeadRequestEffects(in request);
		int exploreToolId = request.GetExploreToolId();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("RequestId", request.RequestId);
		buffer[1] = ("SourceType", request.SourceContext.SourceType);
		buffer[2] = ("SourceId", request.SourceContext.SourceId);
		buffer[3] = ("ExploreToolId", exploreToolId);
		buffer[4] = ("TargetConfigId", request.TargetConfigId);
		buffer[5] = ("NeedRevertSkill", request.NeedRevertSkill);
		instance.Info((ELogModule)122, (ELogAuthor)80, "探索技能高亮请求生效", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private bool CanApplyHeadRequest(in ExploreHighlightRequest request)
	{
		if (ExploreComponent == null || !ExploreComponent.CheckAllowLevelEventHighlightSkill())
		{
			return false;
		}
		int exploreToolId = request.GetExploreToolId();
		if (exploreToolId == 1013 && GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		return RouletteModel.Instance.GetCurrentExploreRouletteListData().IsExploreSkillIdAllowEquip(exploreToolId);
	}

	private bool TryApplyHeadRequestSkill(ref ExploreHighlightRequest request)
	{
		int exploreToolId = request.GetExploreToolId();
		EExploreSkillLayer layer = (request.NeedRevertSkill ? EExploreSkillLayer.LevelEvent : EExploreSkillLayer.Roulette);
		if (request.TargetType == EExploreHighlightTargetType.Item)
		{
			if (!SpecialItemController.Instance.EquipSpecialItem(request.TargetConfigId, needSwitch: true, request.ShowEquipTips, layer))
			{
				return false;
			}
		}
		else if (request.NeedRevertSkill)
		{
			if (CharacterExploreModel.Instance.CheckNeedChangeSkill(exploreToolId, EExploreSkillLayer.LevelEvent))
			{
				RouletteController.Instance.ExploreSkillSetRequest(exploreToolId);
			}
		}
		else if (RouletteModel.Instance.CurrentExploreSkillId != exploreToolId)
		{
			RouletteController.Instance.ExploreSkillSetRequest(exploreToolId);
		}
		CharacterExploreModel.Instance.SetExploreSkillId(exploreToolId, layer, "触发技能高亮");
		request.SkillStateApplied = true;
		Requests[0] = request;
		return true;
	}

	private void AttachActiveHeadRequestEffects(in ExploreHighlightRequest request)
	{
		ShowHighlightPresentation();
		StartQueueMonitoring();
		if (request.CompleteAfterSkillUse)
		{
			EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		}
		TryAddTag(request.HighlightTagId);
	}

	private void ShowHighlightPresentation()
	{
		if (!IsHighlightPresentationVisible)
		{
			IsHighlightPresentationVisible = true;
			ExploreComponent.OnLevelEventHighlightSkillUpdate(enabled: true);
		}
	}

	private void HideHighlightPresentation()
	{
		if (IsHighlightPresentationVisible)
		{
			IsHighlightPresentationVisible = false;
			ExploreComponent?.OnLevelEventHighlightSkillUpdate(enabled: false);
		}
	}

	private void DetachActiveHeadRequestEffects(in ExploreHighlightRequest request)
	{
		TryRemoveTag(request.HighlightTagId);
		RemoveUseSkillEvent();
	}

	private void TryAddTag(int highlightTagId)
	{
		if (TagComponent != null && !TagComponent.HasTag(highlightTagId))
		{
			TagComponent.AddTag(highlightTagId);
		}
	}

	private void TryRemoveTag(int highlightTagId)
	{
		if (TagComponent != null && TagComponent.HasTag(highlightTagId))
		{
			TagComponent.RemoveTag(highlightTagId);
		}
	}

	private void RemoveUseSkillEvent()
	{
		if (EventSystem.Instance.Has<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill))
		{
			EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnUseExploreSkill);
		}
	}

	private void StartQueueMonitoring()
	{
		if (!IsQueueMonitoring)
		{
			EventSystem.Instance.Add(EEventName.OnChangeSelectedExploreId, (Action)OnSelectedExploreTargetChanged);
			IsQueueMonitoring = true;
		}
	}

	private void StopQueueMonitoring()
	{
		if (IsQueueMonitoring)
		{
			EventSystem.Instance.Remove(EEventName.OnChangeSelectedExploreId, (Action)OnSelectedExploreTargetChanged);
			IsQueueMonitoring = false;
		}
	}

	private void StopQueueRuntime()
	{
		HideHighlightPresentation();
		StopQueueMonitoring();
		RemoveUseSkillEvent();
	}

	private void RestoreSkillAfterQueueStopped(in ExploreHighlightRequest request)
	{
		if (!request.SkillStateApplied || !request.NeedRevertSkill)
		{
			return;
		}
		ERouletteExploreId exploreToolId = (ERouletteExploreId)request.GetExploreToolId();
		bool flag = true;
		if (exploreToolId == ERouletteExploreId.辅助机)
		{
			int playerId = CreatureModel.Instance.GetPlayerId();
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
			PlayerFollowableComponent obj = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerFollowableComponent>() : null);
			if (obj != null && obj.IsFollowerEnable())
			{
				flag = false;
			}
		}
		CharacterExploreModel.Instance.ResetExplodeSkillId(EExploreSkillLayer.LevelEvent, "CompleteActiveExploreHighlightRequest");
		if (flag)
		{
			int topLayerExplodeSkillId = CharacterExploreModel.Instance.GetTopLayerExplodeSkillId();
			RouletteController.Instance.ExploreSkillSetRequest(topLayerExplodeSkillId);
		}
		else
		{
			CharacterExploreModel.Instance.SetExploreSkillId((int)exploreToolId, EExploreSkillLayer.Roulette, "取消技能高亮");
		}
	}

	private void ScheduleQueueTimer()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		double num = FindEarliestExpireTime();
		if (num < 0.0)
		{
			StopQueueTimer();
			return;
		}
		double now = TimerSystem.Instance.Now;
		double num2 = num - now;
		double num3 = ((num2 <= 20.0) ? 20.0 : Math.Min(num2, 180000.0));
		double num4 = now + num3;
		if (QueueTimerHandle == null || !TimerSystem.Instance.Has(QueueTimerHandle) || !(QueueTimerWakeTime <= num4))
		{
			StopQueueTimer();
			QueueTimerWakeTime = num4;
			QueueTimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnQueueTimer, (float)num3, (Stat)null, "HighlightExploreSkillLogic.QueueTimer", true, 1f);
		}
	}

	private double FindEarliestExpireTime()
	{
		double num = -1.0;
		for (int i = 0; i < Requests.Count; i++)
		{
			ExploreHighlightRequest exploreHighlightRequest = Requests[i];
			if (!exploreHighlightRequest.IsPermanent && (num < 0.0 || exploreHighlightRequest.ExpireTimeMilliseconds < num))
			{
				num = exploreHighlightRequest.ExpireTimeMilliseconds;
			}
		}
		return num;
	}

	private void StopQueueTimer()
	{
		if (QueueTimerHandle != null && TimerSystem.Instance.Has(QueueTimerHandle))
		{
			TimerSystem.Instance.Remove(QueueTimerHandle);
		}
		QueueTimerHandle = null;
		QueueTimerWakeTime = -1.0;
	}

	private void OnQueueTimer(float deltaMilliseconds)
	{
		QueueTimerHandle = null;
		QueueTimerWakeTime = -1.0;
		HandleRequestTimeouts();
		ScheduleQueueTimer();
	}

	private void OnSelectedExploreTargetChanged()
	{
		if (IsHandlingSelectedTargetChange)
		{
			return;
		}
		IsHandlingSelectedTargetChange = true;
		try
		{
			HandleSelectedTargetChanged();
		}
		finally
		{
			IsHandlingSelectedTargetChange = false;
		}
	}

	private void OnUseExploreSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		ExploreHighlightRequest? activeHeadRequest = GetActiveHeadRequest();
		if (!activeHeadRequest.HasValue)
		{
			return;
		}
		int exploreToolId = activeHeadRequest.Value.GetExploreToolId();
		int num = exploreToolId - 1001 + 210001;
		if (skillId != num)
		{
			SVisionData visionData = PhantomUtil.GetVisionData(exploreToolId);
			if ((UnrealScriptStructProxy)(object)visionData != (UnrealScriptStructProxy)null)
			{
				num = visionData.技能ID;
			}
		}
		if (skillId == num)
		{
			CompleteActiveHeadRequest(EExploreHighlightRemoveReason.SkillUsed);
			ScheduleQueueTimer();
		}
	}

	private static void LogRequestRemoved(in ExploreHighlightRequest request, EExploreHighlightRemoveReason reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("RequestId", request.RequestId);
		buffer[1] = ("SourceType", request.SourceContext.SourceType);
		buffer[2] = ("SourceId", request.SourceContext.SourceId);
		buffer[3] = ("TargetType", request.TargetType);
		buffer[4] = ("TargetConfigId", request.TargetConfigId);
		buffer[5] = ("State", request.State);
		buffer[6] = ("Reason", reason);
		instance.Info((ELogModule)122, (ELogAuthor)105, "探索技能高亮请求移除", (ReadOnlySpan<(string, object)>)buffer);
	}
}
