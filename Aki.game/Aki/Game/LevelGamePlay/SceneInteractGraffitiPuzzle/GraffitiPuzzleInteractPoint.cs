using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractGraffitiPuzzle;

public class GraffitiPuzzleInteractPoint : ExploreInteractPoint, IScenePointInteractState
{
	private enum EInteractState
	{
		Unaligned,
		Waiting,
		Eligible,
		Requesting,
		Completed
	}

	private sealed class RuntimePointPair
	{
		public readonly Vector SourcePosition = Vector.Create();

		public readonly Vector TargetPosition = Vector.Create();

		public double ErrorRange;
	}

	private const int INVALID_SCENE_INTERACTION_HANDLE_ID = -1;

	private readonly IExploreSkillGraffitiPuzzle GraffitiConfig;

	private readonly List<RuntimePointPair> RuntimePointPairs = new List<RuntimePointPair>();

	private readonly List<int> HighlightedSceneInteractionHandleIds = new List<int>();

	private FVector2D SourceScreenPosition = new FVector2D();

	private FVector2D TargetScreenPosition = new FVector2D();

	private EInteractState State;

	private bool IsConfigValid;

	private bool IsRegistered;

	private bool WasBestPoint;

	private string? LastResetReason;

	private double AlignStartTimestamp;

	private int ViewportWidth;

	private int ViewportHeight;

	public bool IsEligible => State == EInteractState.Eligible;

	public GraffitiPuzzleInteractPoint(ExploreInteractPointContext context)
		: base(context)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		GraffitiConfig = (IExploreSkillGraffitiPuzzle)context.Config.Option;
	}

	protected override void OnInit()
	{
		IsConfigValid = TryBuildRuntimePointPairs();
		if (IsConfigValid)
		{
			LogDebug("交互点初始化成功", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected override void OnClear()
	{
		ResetAlignment("交互点清理");
		GraffitiPuzzleInteractController.Instance.UnregisterCandidate(this);
		RuntimePointPairs.Clear();
		IsConfigValid = false;
		LogDebug("交互点已清理", default(ReadOnlySpan<(string, object)>));
	}

	protected override bool OnCheckPointCondition(IEntitySceneInteractPointConditionParam conditionParam)
	{
		return State == EInteractState.Eligible;
	}

	public override ESceneInteractType GetInteractType()
	{
		return ESceneInteractType.GraffitiPuzzle;
	}

	public override bool ShouldCreateView()
	{
		return false;
	}

	public void SetInteractState(ScenePointInteractStateContext context)
	{
		SyncBestPointLog(context.IsBestInteractPoint);
		GraffitiPuzzleInteractController.Instance.UpdateBestCandidate(this, State == EInteractState.Eligible && context.IsBestInteractPoint);
		EInteractState state = State;
		if ((uint)(state - 3) <= 1u)
		{
			return;
		}
		if (!IsPlayerInRange())
		{
			ResetAlignment(string.Empty);
			return;
		}
		if (!IsConfigValid)
		{
			ResetAlignment("配置无效", isError: true);
			return;
		}
		if (State == EInteractState.Eligible && !context.IsBestInteractPoint)
		{
			ResetAlignment("Eligible点未成为或失去BestPoint");
			return;
		}
		if (State != EInteractState.Eligible && context.HasBestInteractPoint && !context.IsBestInteractPoint)
		{
			ResetAlignment("被其他交互点竞争打断");
			return;
		}
		if (!context.IsContextValid || !context.IsCameraContextValid)
		{
			ResetAlignment("玩家或相机上下文无效", isError: true);
			return;
		}
		if (GetLockWeight(context.PlayerLocation) <= -3.402823466E+38)
		{
			ResetAlignment("交互权重无效");
			return;
		}
		EGraffitiAlignmentCheckResult eGraffitiAlignmentCheckResult = CheckAlignment(out var failedPairIndex);
		switch (eGraffitiAlignmentCheckResult)
		{
		case EGraffitiAlignmentCheckResult.NotAligned:
			ResetAlignment("视差未对齐");
			break;
		default:
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AlignmentResult", eGraffitiAlignmentCheckResult);
			buffer[1] = ("PairIndex", failedPairIndex);
			LogError("视差对齐检测异常", buffer);
			ResetAlignment("视差检测异常", isError: true);
			break;
		}
		case EGraffitiAlignmentCheckResult.Aligned:
			if (State == EInteractState.Unaligned)
			{
				if (!ApplySceneHighlight())
				{
					ResetAlignment("添加场景高亮失败", isError: true);
					break;
				}
				AlignStartTimestamp = TimerSystem.GameplayTimeInstance.Now;
				LastResetReason = null;
				ChangeState(EInteractState.Waiting, "视差对齐，开始等待");
			}
			if (State == EInteractState.Waiting && !(TimerSystem.GameplayTimeInstance.Now - AlignStartTimestamp < (double)GetAlignDurationMilliseconds()))
			{
				ChangeState(EInteractState.Eligible, "等待完成，允许参与搜索");
				RegisterCandidate();
			}
			break;
		}
	}

	public int GetInteractStateTag()
	{
		return 0;
	}

	public List<ActionInfo>? GetActions()
	{
		return GraffitiConfig.Actions;
	}

	public int GetDebugPointPairCount()
	{
		return RuntimePointPairs.Count;
	}

	public bool TryGetDebugPointPair(int pairIndex, Vector sourcePosition, Vector targetPosition, out double errorRange)
	{
		if (pairIndex < 0 || pairIndex >= RuntimePointPairs.Count)
		{
			errorRange = 0.0;
			return false;
		}
		RuntimePointPair runtimePointPair = RuntimePointPairs[pairIndex];
		sourcePosition.DeepCopy(runtimePointPair.SourcePosition);
		targetPosition.DeepCopy(runtimePointPair.TargetPosition);
		errorRange = runtimePointPair.ErrorRange;
		return true;
	}

	public void MarkRequesting()
	{
		if (State != EInteractState.Eligible)
		{
			LogError("进入请求状态时点位不是Eligible", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RemoveSceneHighlight();
		UnregisterCandidate();
		ChangeState(EInteractState.Requesting, "开始请求Actions");
	}

	public void MarkRequestFailed(string reason)
	{
		if (State == EInteractState.Completed)
		{
			LogError("已完成点位收到请求失败", ("Reason", (object)reason));
		}
		else
		{
			ResetAlignment(reason, isError: true);
		}
	}

	public void MarkCompleted()
	{
		RemoveSceneHighlight();
		UnregisterCandidate();
		ChangeState(EInteractState.Completed, "Actions执行成功，交互完成");
	}

	public void HandleControllerReset(string reason)
	{
		IsRegistered = false;
		ResetAlignment(reason, isError: true);
	}

	private float GetAlignDurationMilliseconds()
	{
		return GraffitiConfig.AlignDuration * 1000f;
	}

	private EGraffitiAlignmentCheckResult CheckAlignment(out int failedPairIndex)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		failedPairIndex = -1;
		if (!IsConfigValid || RuntimePointPairs.Count == 0)
		{
			return EGraffitiAlignmentCheckResult.InvalidConfig;
		}
		APlayerController playerController = Global.PlayerController;
		if (playerController == null)
		{
			return EGraffitiAlignmentCheckResult.InvalidViewport;
		}
		ViewportWidth = 0;
		ViewportHeight = 0;
		playerController.GetViewportSize(ref ViewportWidth, ref ViewportHeight);
		if (ViewportWidth <= 0 || ViewportHeight <= 0)
		{
			return EGraffitiAlignmentCheckResult.InvalidViewport;
		}
		int num = 0;
		while (num < RuntimePointPairs.Count)
		{
			RuntimePointPair runtimePointPair = RuntimePointPairs[num];
			FVectorDouble val = runtimePointPair.SourcePosition.ToUeVector(false);
			if (UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref SourceScreenPosition, false))
			{
				FVectorDouble val2 = runtimePointPair.TargetPosition.ToUeVector(false);
				if (UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref TargetScreenPosition, false))
				{
					float num2 = Math.Abs(SourceScreenPosition.X - TargetScreenPosition.X) / (float)ViewportWidth;
					float num3 = Math.Abs(SourceScreenPosition.Y - TargetScreenPosition.Y) / (float)ViewportHeight;
					if ((double)num2 > runtimePointPair.ErrorRange || (double)num3 > runtimePointPair.ErrorRange)
					{
						failedPairIndex = num;
						return EGraffitiAlignmentCheckResult.NotAligned;
					}
					num++;
					continue;
				}
			}
			failedPairIndex = num;
			return EGraffitiAlignmentCheckResult.ProjectionFailed;
		}
		return EGraffitiAlignmentCheckResult.Aligned;
	}

	private bool ApplySceneHighlight()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		RemoveSceneHighlight();
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GraffitiConfig.HighlightTag);
		if (!gameplayTagById.HasValue)
		{
			LogError("场景高亮Tag不存在", ("HighlightTagId", (object)GraffitiConfig.HighlightTag));
			return false;
		}
		foreach (int item in GraffitiConfig.HighlightEntityIds ?? new List<int>())
		{
			if (item <= 0)
			{
				LogError("场景高亮目标PbDataId无效", ("TargetPbDataId", (object)item));
				RemoveSceneHighlight();
				return false;
			}
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByPbDataId.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
			}
			int num = ((SceneItemActorComponent)obj)?.GetSceneInteractionLevelHandleId() ?? (-1);
			if (entityByPbDataId == null || !entityByPbDataId.Valid || num == -1)
			{
				LogError("场景高亮目标实体或场景交互Handle不存在", ("TargetPbDataId", (object)item));
				RemoveSceneHighlight();
				return false;
			}
			SceneInteractionManager.Get().PlayExtraEffectByTag(num, gameplayTagById.Value, jumpToEnd: false);
			HighlightedSceneInteractionHandleIds.Add(num);
		}
		LogDebug("已播放场景高亮", ("EntityCount", (object)HighlightedSceneInteractionHandleIds.Count));
		return true;
	}

	private void RemoveSceneHighlight()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (HighlightedSceneInteractionHandleIds.Count == 0)
		{
			return;
		}
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GraffitiConfig.HighlightTag);
		if (!gameplayTagById.HasValue)
		{
			LogError("停止场景高亮时Tag不存在", ("HighlightTagId", (object)GraffitiConfig.HighlightTag));
			HighlightedSceneInteractionHandleIds.Clear();
			return;
		}
		foreach (int highlightedSceneInteractionHandleId in HighlightedSceneInteractionHandleIds)
		{
			SceneInteractionManager.Get().StopExtraEffectByTag(highlightedSceneInteractionHandleId, gameplayTagById.Value);
		}
		HighlightedSceneInteractionHandleIds.Clear();
		LogDebug("已停止场景高亮", default(ReadOnlySpan<(string, object)>));
	}

	private void RegisterCandidate()
	{
		if (!IsRegistered)
		{
			GraffitiPuzzleInteractController.Instance.RegisterCandidate(this);
			IsRegistered = true;
		}
	}

	private void UnregisterCandidate()
	{
		if (IsRegistered)
		{
			IsRegistered = false;
			GraffitiPuzzleInteractController.Instance.UnregisterCandidate(this);
		}
	}

	private void ResetAlignment(string reason, bool isError = false)
	{
		if (State != EInteractState.Completed)
		{
			bool flag = State != EInteractState.Unaligned || HighlightedSceneInteractionHandleIds.Count > 0 || IsRegistered;
			bool num = isError && LastResetReason != reason;
			RemoveSceneHighlight();
			UnregisterCandidate();
			AlignStartTimestamp = 0.0;
			ChangeState(EInteractState.Unaligned, reason);
			LastResetReason = reason;
			if (num && !flag)
			{
				LogError("重置对齐流程", ("Reason", (object)reason));
			}
		}
	}

	private void ChangeState(EInteractState newState, string reason)
	{
		if (State != newState)
		{
			_ = State;
			State = newState;
		}
	}

	private void SyncBestPointLog(bool isBestPoint)
	{
		if (WasBestPoint != isBestPoint)
		{
			WasBestPoint = isBestPoint;
		}
	}

	private bool TryBuildRuntimePointPairs()
	{
		RuntimePointPairs.Clear();
		List<IGraffitiPointPair> pointPairs = GraffitiConfig.PointPairs;
		if (pointPairs == null || pointPairs.Count <= 0)
		{
			LogConfigError("PointPairs为空");
			return false;
		}
		if (GraffitiConfig.AlignDuration < 0f)
		{
			LogConfigError("AlignDuration小于0");
			return false;
		}
		List<int> highlightEntityIds = GraffitiConfig.HighlightEntityIds;
		if (highlightEntityIds == null || highlightEntityIds.Count <= 0)
		{
			LogConfigError("HighlightEntityIds为空");
			return false;
		}
		if (GraffitiConfig.HighlightTag == 0)
		{
			LogConfigError("场景高亮Tag无效");
			return false;
		}
		for (int i = 0; i < pointPairs.Count; i++)
		{
			IGraffitiPointPair val = pointPairs[i];
			if (((val != null) ? val.SourcePos : null) == null || val.TargetPos == null || !double.IsFinite(val.ErrorRange) || val.ErrorRange <= 0f || val.ErrorRange > 1f)
			{
				LogConfigError("PointPair配置非法", i);
				RuntimePointPairs.Clear();
				return false;
			}
			RuntimePointPair runtimePointPair = new RuntimePointPair
			{
				ErrorRange = val.ErrorRange
			};
			runtimePointPair.SourcePosition.FromConfigVector(val.SourcePos);
			runtimePointPair.TargetPosition.FromConfigVector(val.TargetPos);
			RuntimePointPairs.Add(runtimePointPair);
		}
		return true;
	}

	private void LogConfigError(string reason, int pairIndex = -1)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Reason", reason);
		buffer[1] = ("PairIndex", pairIndex);
		LogError("交互点配置异常", buffer);
	}

	private void LogDebug(string message, params ReadOnlySpan<(string, object?)> extraFields)
	{
		(string, object)[] array = new (string, object)[extraFields.Length + 2];
		array[0] = ("State", State);
		array[1] = ("PointEntityId", GetEntityHandle().PbDataId);
		extraFields.CopyTo(array.AsSpan(2));
	}

	private void LogError(string message, params ReadOnlySpan<(string, object?)> extraFields)
	{
		LogList<(string, object)> val = new LogList<(string, object)>();
		((List<(string, object)>)(object)val).Add(("State", (object)State));
		((List<(string, object)>)(object)val).Add(("PointEntityId", (object)GetEntityHandle().PbDataId));
		ReadOnlySpan<(string, object)> readOnlySpan = extraFields;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			(string, object) item = readOnlySpan[i];
			((List<(string, object)>)(object)val).Add(item);
		}
		Log.Instance.ErrorWithLogList((ELogModule)103, (ELogAuthor)105, "[GraffitiPuzzle] " + message, val);
	}
}
