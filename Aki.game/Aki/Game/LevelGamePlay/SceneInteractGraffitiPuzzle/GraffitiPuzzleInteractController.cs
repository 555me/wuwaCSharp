using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractGraffitiPuzzle;

[Controller(0)]
public class GraffitiPuzzleInteractController : ControllerBase
{
	private const int COMPLETION_SKILL_ID = 210078;

	private const int ITEM_ID = 71900001;

	private const float PERMANENT_HIGHLIGHT_DURATION_SECONDS = -1f;

	private const string SKILL_HIGHLIGHT_TAG_NAME = "角色.Common.技能通用标识.共鸣力罐头.吸收涂鸦";

	private const string COMPLETION_TICK_REASON = "GraffitiPuzzleInteractController.CompletionNextTick";

	private readonly HashSet<GraffitiPuzzleInteractPoint> Candidates = new HashSet<GraffitiPuzzleInteractPoint>();

	private GraffitiPuzzleInteractPoint? RequestingPoint;

	private TimerHandle? CompletionTimer;

	private int? InteractingPointId;

	private bool IsListeningSkill;

	private GraffitiPuzzleInteractPoint? SkillHighlightPoint;

	private ExploreHighlightRequestHandle SkillHighlightHandle;

	private string? LastSkillHighlightError;

	private int LastSkillHighlightErrorPointId;

	private static readonly int SkillHighlightTagId;

	private static GraffitiPuzzleInteractController? _Instance;

	public static GraffitiPuzzleInteractController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ResetController("Controller清理");
		DestroyDebugView();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetController("离开关卡");
		DestroyDebugView();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ResetController("切换模式");
		DestroyDebugView();
		return true;
	}

	public void RegisterCandidate(GraffitiPuzzleInteractPoint point)
	{
		if (Candidates.Add(point))
		{
			LogDebug("注册候选点", point, ("CandidateCount", (object)Candidates.Count));
			RefreshSkillListener();
		}
	}

	public void UnregisterCandidate(GraffitiPuzzleInteractPoint point)
	{
		if (Candidates.Remove(point))
		{
			LogDebug("反注册候选点", point, ("CandidateCount", (object)Candidates.Count));
			RefreshSkillListener();
		}
		if (SkillHighlightPoint == point)
		{
			HideOwnedSkillHighlight("候选点反注册");
		}
		if (RequestingPoint == point)
		{
			LogInfo("请求期间交互点被清理", point, default(ReadOnlySpan<(string, object)>));
			ClearCompletionTimer();
			ClearInteractingPoint();
			RequestingPoint = null;
		}
	}

	public void UpdateBestCandidate(GraffitiPuzzleInteractPoint point, bool isBestCandidate)
	{
		if (!isBestCandidate)
		{
			if (SkillHighlightPoint == point)
			{
				HideOwnedSkillHighlight("失去BestPoint");
			}
		}
		else if (!Candidates.Contains(point) || !point.IsEligible)
		{
			LogSkillHighlightErrorOnce("BestPoint不是有效候选点", point);
		}
		else
		{
			EnsureSkillHighlight(point);
		}
	}

	private void RefreshSkillListener()
	{
		bool flag = Candidates.Count > 0;
		if (flag != IsListeningSkill)
		{
			if (flag)
			{
				EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
				LogDebug("开始监听完成技能", null, ("CompletionSkillId", (object)210078));
			}
			else
			{
				EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
				LogDebug("停止监听完成技能", null, ("CompletionSkillId", (object)210078));
			}
			IsListeningSkill = flag;
		}
	}

	private void OnCharUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		if (skillId != 210078 || !isAutonomousProxy)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
			{
				if (entityId != getCurrentEntity.Id)
				{
					return;
				}
				if (CompletionTimer != null || RequestingPoint != null)
				{
					LogInfo("忽略重复的完成技能事件", RequestingPoint, ("EventEntityId", (object)entityId));
					return;
				}
				GraffitiPuzzleInteractPoint graffitiPuzzleInteractPoint = GetPlayerInteractComponent()?.GetBestInteractPoint() as GraffitiPuzzleInteractPoint;
				if (graffitiPuzzleInteractPoint == null || !Candidates.Contains(graffitiPuzzleInteractPoint) || !graffitiPuzzleInteractPoint.IsEligible)
				{
					LogInfo("完成技能触发时BestPoint已失效", graffitiPuzzleInteractPoint, ("EventEntityId", (object)entityId));
					return;
				}
				LogDebug("命中完成技能，等待下一Tick复验", graffitiPuzzleInteractPoint, ("EventEntityId", (object)entityId));
				CompletionTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)OnCompletionNextTick, (Stat)null, "GraffitiPuzzleInteractController.CompletionNextTick");
				if (CompletionTimer == null)
				{
					LogError("创建完成复验定时器失败", graffitiPuzzleInteractPoint, default(ReadOnlySpan<(string, object)>));
				}
				return;
			}
		}
		LogError("收到完成技能事件时当前角色不存在", null, ("EventEntityId", (object)entityId));
	}

	private void OnCompletionNextTick(float _)
	{
		CompletionTimer = null;
		PlayerSceneInteractComponent playerInteractComponent = GetPlayerInteractComponent();
		GraffitiPuzzleInteractPoint graffitiPuzzleInteractPoint = playerInteractComponent?.GetBestInteractPoint() as GraffitiPuzzleInteractPoint;
		if (playerInteractComponent == null || graffitiPuzzleInteractPoint == null)
		{
			LogInfo("完成复验时玩家交互组件或BestPoint已失效", graffitiPuzzleInteractPoint, default(ReadOnlySpan<(string, object)>));
		}
		else if (!Candidates.Contains(graffitiPuzzleInteractPoint) || !graffitiPuzzleInteractPoint.IsEligible)
		{
			LogInfo("完成复验时BestPoint已不是有效候选点", graffitiPuzzleInteractPoint, default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			BeginRequestActions(playerInteractComponent, graffitiPuzzleInteractPoint);
		}
	}

	private void BeginRequestActions(PlayerSceneInteractComponent interactComponent, GraffitiPuzzleInteractPoint point)
	{
		if (RequestingPoint != null || InteractingPointId.HasValue)
		{
			LogError("Actions请求重复提交", point, default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<ActionInfo> actions = point.GetActions();
		long creatureDataId = point.GetEntityHandle().CreatureDataId;
		if (actions == null || actions.Count <= 0)
		{
			LogError("Actions为空", point, default(ReadOnlySpan<(string, object)>));
			point.MarkRequestFailed("Actions为空");
			return;
		}
		if (creatureDataId <= 0)
		{
			LogError("目标CreatureDataId无效", point, ("CreatureDataId", (object)creatureDataId));
			point.MarkRequestFailed("CreatureDataId无效");
			return;
		}
		int? num = interactComponent.AddInteractingPoint(point);
		if (!num.HasValue)
		{
			LogError("加入InteractingPoint失败", point, default(ReadOnlySpan<(string, object)>));
			point.MarkRequestFailed("加入InteractingPoint失败");
			return;
		}
		point.MarkRequesting();
		HideOwnedSkillHighlight("开始请求Actions");
		RequestingPoint = point;
		InteractingPointId = num.Value;
		LogDebug("开始请求Actions", point, ("CreatureDataId", (object)creatureDataId));
		ExploreSkillActionGroupRequest val = ExploreSkillActionGroupRequest.Create();
		val.EntityId = creatureDataId;
		val.Type = (ExploreSkillActionGroupType)3;
		Net.Instance.Call((ERequestMessageId)16848, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)OnRequestActionResponse, 0);
	}

	private void OnRequestActionResponse(IMessage? message, CallbackStatus? status)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		GraffitiPuzzleInteractPoint requestingPoint = RequestingPoint;
		if (requestingPoint == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CallbackFinished", (status != null) ? new bool?(status.IsJobFinished) : ((bool?)null));
			buffer[1] = ("CallbackCount", (status != null) ? new int?(status.CallbackCount) : ((int?)null));
			LogError("Actions请求返回时请求点不存在", null, buffer);
			return;
		}
		ClearInteractingPoint();
		RequestingPoint = null;
		ExploreSkillActionGroupResponse val = (ExploreSkillActionGroupResponse)(object)((message is ExploreSkillActionGroupResponse) ? message : null);
		if (val == null)
		{
			LogError("Actions请求返回空响应", requestingPoint, default(ReadOnlySpan<(string, object)>));
			requestingPoint.MarkRequestFailed("请求返回空响应");
		}
		else if ((int)val.Code != 0)
		{
			LogError("Actions请求失败", requestingPoint, ("ErrorCode", (object)val.Code));
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, (EResponseMessageId)18771);
			requestingPoint.MarkRequestFailed($"请求失败:{val.Code}");
		}
		else
		{
			LogDebug("Actions请求成功", requestingPoint, default(ReadOnlySpan<(string, object)>));
			requestingPoint.MarkCompleted();
		}
	}

	private void ResetController(string reason)
	{
		HideOwnedSkillHighlight(reason);
		ClearCompletionTimer();
		ClearInteractingPoint();
		if (RequestingPoint != null)
		{
			RequestingPoint.MarkRequestFailed(reason);
			RequestingPoint = null;
		}
		foreach (GraffitiPuzzleInteractPoint candidate in Candidates)
		{
			candidate.HandleControllerReset(reason);
		}
		Candidates.Clear();
		RefreshSkillListener();
	}

	private void EnsureSkillHighlight(GraffitiPuzzleInteractPoint point)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (SkillHighlightHandle.IsValid && SkillHighlightPoint == point)
		{
			return;
		}
		BaseExploreComponent activeExploreComponent = CharacterExploreModel.Instance.GetActiveExploreComponent();
		if (activeExploreComponent == null)
		{
			LogSkillHighlightErrorOnce("活动探索组件不存在", point);
			return;
		}
		if (InventoryModel.Instance.GetItemCountByConfigId(71900001) <= 0)
		{
			LogSkillHighlightErrorOnce("玩家未持有拼凑涂鸦道具", point);
			return;
		}
		Nullable config = SpecialItemConfig.Instance.GetConfig(71900001);
		if (config.HasValue)
		{
			SpecialItem value = config.Value;
			if (value.SpecialItemType == 0)
			{
				if (SkillHighlightTagId == 0)
				{
					LogSkillHighlightErrorOnce("拼凑涂鸦技能高亮Tag未注册", point);
					return;
				}
				ExploreHighlightRequestHandle skillHighlightHandle = activeExploreComponent.RequestExploreItemHighlight(ExploreHighlightRequestSourceContext.Gameplay(point.GetEntityHandle().PbDataId), 71900001, -1f, needRevertSkill: true, "角色.Common.技能通用标识.共鸣力罐头.吸收涂鸦", completeAfterSkillUse: false);
				if (!skillHighlightHandle.IsValid)
				{
					LogSkillHighlightErrorOnce("拼凑涂鸦技能高亮请求失败", point);
					return;
				}
				SkillHighlightHandle = skillHighlightHandle;
				SkillHighlightPoint = point;
				LastSkillHighlightError = null;
				LastSkillHighlightErrorPointId = 0;
				LogDebug("已请求切换并高亮拼凑涂鸦道具技能", point, ("ItemId", (object)71900001));
				return;
			}
		}
		LogSkillHighlightErrorOnce("特殊道具配置不存在或不是可装备类型", point);
	}

	private void HideOwnedSkillHighlight(string reason)
	{
		if (SkillHighlightHandle.IsValid)
		{
			CharacterExploreModel.Instance.GetActiveExploreComponent()?.CancelExploreHighlightRequest(SkillHighlightHandle);
			GraffitiPuzzleInteractPoint? skillHighlightPoint = SkillHighlightPoint;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("ItemId", 71900001);
			LogDebug("已取消拼凑涂鸦道具技能高亮", skillHighlightPoint, buffer);
		}
		SkillHighlightPoint = null;
		SkillHighlightHandle = ExploreHighlightRequestHandle.Invalid;
		LastSkillHighlightError = null;
		LastSkillHighlightErrorPointId = 0;
	}

	private void LogSkillHighlightErrorOnce(string reason, GraffitiPuzzleInteractPoint? point)
	{
		int num = point?.GetEntityHandle().PbDataId ?? 0;
		if (!(LastSkillHighlightError == reason) || LastSkillHighlightErrorPointId != num)
		{
			LastSkillHighlightError = reason;
			LastSkillHighlightErrorPointId = num;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("ItemId", 71900001);
			LogError("建立拼凑涂鸦道具技能高亮失败", point, buffer);
		}
	}

	private void ClearCompletionTimer()
	{
		if (CompletionTimer != null && TimerSystem.GameplayTimeInstance.Has(CompletionTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(CompletionTimer);
		}
		CompletionTimer = null;
	}

	private void ClearInteractingPoint()
	{
		if (InteractingPointId.HasValue)
		{
			PlayerSceneInteractComponent playerInteractComponent = GetPlayerInteractComponent();
			if (playerInteractComponent == null)
			{
				LogInfo("清理InteractingPoint时玩家交互组件已不存在", RequestingPoint, default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				playerInteractComponent.RemoveInteractingPoint(InteractingPointId.Value);
			}
			InteractingPointId = null;
		}
	}

	private static void DestroyDebugView()
	{
	}

	private static PlayerSceneInteractComponent? GetPlayerInteractComponent()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		if (!id.HasValue)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(id.Value);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>();
	}

	private static void LogDebug(string message, GraffitiPuzzleInteractPoint? point, params ReadOnlySpan<(string, object?)> extraFields)
	{
		(string, object)[] array = new (string, object)[extraFields.Length + 1];
		array[0] = ("PointEntityId", point?.GetEntityHandle().PbDataId);
		extraFields.CopyTo(array.AsSpan(1));
	}

	private static void LogError(string message, GraffitiPuzzleInteractPoint? point, params ReadOnlySpan<(string, object?)> extraFields)
	{
		LogList<(string, object)> val = new LogList<(string, object)>();
		((List<(string, object)>)(object)val).Add(("PointEntityId", (object)point?.GetEntityHandle().PbDataId));
		((List<(string, object)>)(object)val).Add(("CompletionSkillId", (object)210078));
		ReadOnlySpan<(string, object)> readOnlySpan = extraFields;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			(string, object) item = readOnlySpan[i];
			((List<(string, object)>)(object)val).Add(item);
		}
		Log.Instance.ErrorWithLogList((ELogModule)103, (ELogAuthor)105, "[GraffitiPuzzle] " + message, val);
	}

	private static void LogInfo(string message, GraffitiPuzzleInteractPoint? point, params ReadOnlySpan<(string, object?)> extraFields)
	{
		(string, object)[] array = new (string, object)[extraFields.Length + 2];
		array[0] = ("PointEntityId", point?.GetEntityHandle().PbDataId);
		array[1] = ("CompletionSkillId", 210078);
		extraFields.CopyTo(array.AsSpan(2));
		Log.Instance.Info((ELogModule)103, (ELogAuthor)105, "[GraffitiPuzzle] " + message, (ReadOnlySpan<(string, object)>)array);
	}

	public static GraffitiPuzzleInteractController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GraffitiPuzzleInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GraffitiPuzzleInteractController()
	{
		SkillHighlightTagId = GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.共鸣力罐头.吸收涂鸦"];
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
