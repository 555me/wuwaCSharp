using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestItem : UiPanelBase
{
	private class EQuestItemComponent
	{
		public const int TrackIcon = 0;

		public const int LockIcon = 1;

		public const int QuestNameText1 = 2;

		public const int QuestDistanceText1 = 3;

		public const int Toggle = 4;

		public const int ColorSprite = 5;

		public const int RedDot = 6;

		public const int YellowDot = 7;

		public const int FunctionIcon = 8;

		public const int FunctionSpriteIcon = 9;

		public const int ConditionText = 10;

		public const int QuestTagRoot = 11;

		public const int QuestTagBgSprite = 12;

		public const int QuestTagText = 13;

		public const int FocusModeSprite = 14;

		public const int CircleSprite = 15;

		public const int TrackBgSprite = 16;
	}

	private const int TICK_INTERVAL = 1000;

	private const int ONLINE_LIMIT_TAG_ID = 9;

	public int QuestId;

	public long TreeId;

	public int QuestType;

	private bool IsNeedCountDown;

	private float TickTime;

	private readonly TQuestItemSelectHandle? ToggleSelectHandle;

	private UUIExtendToggleSpriteTransition? ToggleSpriteComponent;

	public QuestItem(TQuestItemSelectHandle? toggleSelectHandle)
	{
		ToggleSelectHandle = toggleSelectHandle;
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetItem(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
		ToggleSpriteComponent = (UUIExtendToggleSpriteTransition?)(object)((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null);
		((ULGUIBehaviour)ToggleSpriteComponent).SetEnable(false);
		GetItem(7).SetColor(ToggleSpriteComponent.TransitionState.CheckedHoverState.Color);
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void OnTick(float delta)
	{
		if (QuestId != 0)
		{
			if (TickTime > 1000f)
			{
				TickTime -= 1000f;
				UpdateCountDownText(QuestId, bSendEvent: true);
			}
			TickTime += delta;
		}
	}

	public void UpdateItem(int inQuestId, int inQuestType)
	{
		QuestId = inQuestId;
		QuestType = inQuestType;
		UpdateToggle();
		UpdateTrackIconActive();
		Quest quest = QuestNewModel.Instance.GetQuest(QuestId);
		if (quest == null)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "任务界面任务Item更新时找不到任务", new ReadOnlySpan<(string, object)>(("任务Id", (object)QuestId)));
			return;
		}
		TreeId = quest.TreeId.GetValueOrDefault();
		SetColorSprite(quest);
		SetCircleSprite(quest);
		SetLockIcon();
		SetTrackIcon(quest);
		UpdateQuestName(quest);
		UpdateDistance(quest);
		UpdateFunctionIcon(quest);
		SetConditionText(quest);
		SetQuestTag(quest);
		bool uIActive = QuestNewModel.Instance.IsInFocusOnQuest(QuestId);
		UUISprite? sprite = GetSprite(14);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.QuestViewItem, GetItem(6), null, QuestId);
	}

	public void SetActiveItem(bool value)
	{
		SetActive(value);
		if (!value)
		{
			RedDotController.Instance.UnBindRedDot(ERedDotName.QuestViewItem);
		}
	}

	private void SetColorSprite(TQuest quest)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		string questTypeColor = QuestNewConfig.Instance.GetQuestTypeColor((int)quest.Type);
		UUISprite sprite = GetSprite(5);
		if (StringUtils.IsEmpty(questTypeColor))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetColor(FColor.FromHex(questTypeColor));
	}

	private void SetCircleSprite(TQuest quest)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(15);
		if (!QuestNewModel.Instance.IsQuestUnlock(QuestId))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		string questMainTypeCircleColor = QuestNewConfig.Instance.GetQuestMainTypeCircleColor((int)quest.Type);
		if (StringUtils.IsEmpty(questMainTypeCircleColor))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetColor(FColor.FromHex(questMainTypeCircleColor));
	}

	private void SetLockIcon()
	{
		string questLockIconPath = QuestNewModel.Instance.GetQuestLockIconPath(QuestId);
		UUISprite sprite = GetSprite(1);
		if (StringUtils.IsEmpty(questLockIconPath))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		if (QuestNewModel.Instance.GetCurTrackedQuest()?.Id == QuestId)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		SetSpriteByPath(questLockIconPath, sprite, setSize: true);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void SetTrackIcon(Quest quest)
	{
		SetSpriteByPath(QuestNewConfig.Instance.GetQuestTypeMark(quest.QuestMarkId), GetSprite(0), setSize: false);
	}

	private void SetTrackBgSprite()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(16);
		Quest quest = QuestNewModel.Instance.GetQuest(QuestId);
		if (quest == null)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		string questMainTypeTrackBgColor = QuestNewConfig.Instance.GetQuestMainTypeTrackBgColor((int)quest.Type);
		if (StringUtils.IsEmpty(questMainTypeTrackBgColor))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetColor(FColor.FromHex(questMainTypeTrackBgColor));
	}

	public void UpdateTrackIconActive()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(4).ToggleState;
		bool uIActive = QuestId == QuestNewModel.Instance.GetCurTrackedQuest()?.Id;
		RefreshYellowItemShowState(toggleState);
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
		SetTrackBgSprite();
	}

	private void UpdateToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleSelectHandle(QuestId);
		}
	}

	private void UpdateQuestName(Quest quest)
	{
		GetText(2).SetText(quest.Name, true);
	}

	private void UpdateDistance(Quest quest)
	{
		UUIText text = GetText(3);
		if (quest.IsSuspend())
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		BehaviorNodeBase currentActiveChildQuestNode = quest.GetCurrentActiveChildQuestNode();
		if (currentActiveChildQuestNode == null)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		if (!GeneralLogicTreeController.Instance.IsShowNodeTrackDistance(quest.TreeId.Value, currentActiveChildQuestNode.NodeId))
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(quest.TreeId.Value);
		if (behaviorTree == null)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		if (MapUtil.GetDungeonsRelation(CreatureModel.Instance.GetInstanceId(), behaviorTree.DungeonId) == EDungeonRelationType.DifferentWorld)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		double? trackDistance = quest.GetTrackDistance(currentActiveChildQuestNode.NodeId);
		if (quest.IsInTrackRange() || !trackDistance.HasValue || trackDistance <= 0.0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalText(text, "Meter", new _003C_003Ez__ReadOnlySingleElementList<object>(trackDistance));
		((UUIItem)text).SetUIActive(true);
	}

	public void UpdateFunctionIcon(Quest quest)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(8);
		UUISprite sprite = GetSprite(9);
		if (quest == null || (int)quest.Type != 7 || !quest.FunctionId.HasValue || quest.FunctionId == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		Nullable config = ConfigFunctionConditionByFunctionId.GetConfig(quest.FunctionId.Value, true);
		if (!config.HasValue)
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		FunctionCondition value = config.Value;
		if (!StringUtils.IsBlank(value.Icon))
		{
			value = config.Value;
			SetTextureByPath(value.Icon, texture);
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		value = config.Value;
		if (!StringUtils.IsBlank(value.IconSprite))
		{
			value = config.Value;
			SetSpriteByPath(value.IconSprite, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private void SetConditionText(Quest quest)
	{
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		IsNeedCountDown = false;
		UUIText text = GetText(10);
		EQuestSpecialState questSpecialState = instance.GetQuestSpecialState(quest);
		string text2 = null;
		string text3 = null;
		switch (questSpecialState)
		{
		case EQuestSpecialState.Suspend:
		{
			string? suspendText = quest.GetSuspendText();
			text2 = ((suspendText != null) ? suspendText.Split('，')[0] : null);
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		}
		case EQuestSpecialState.LockQuestSuspendByOnline:
			text2 = TextConfig.Instance.GetTextById("SuspendByOnline") ?? "SuspendByOnline";
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		case EQuestSpecialState.RefOccupiedEntity:
		{
			string? refOccupiedEntityText = quest.GetRefOccupiedEntityText();
			text2 = ((refOccupiedEntityText != null) ? refOccupiedEntityText.Split('，')[0] : null);
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		}
		case EQuestSpecialState.PreShow:
			text2 = QuestNewModel.Instance.GetShowQuestConditionDescribe(quest.Id);
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		case EQuestSpecialState.LockByLackResource:
			text2 = ConfigMultiTextLang.GetLocalTextNew("DownloadResource", (string)null) ?? "DownloadResource";
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		case EQuestSpecialState.HasRecommendQuest:
		{
			List<int> recommendPreQuest = quest.GetRecommendPreQuest();
			string item = "";
			if (recommendPreQuest != null && recommendPreQuest.Count > 0)
			{
				item = QuestNewModel.Instance.GetQuest(recommendPreQuest[0])?.Name ?? "";
			}
			LguiUtil.Instance.SetLocalText(text, "QuestRecommendTip", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			text3 = ConfigCommonParamById.GetStringConfig("TaskRemindColor") ?? "";
			break;
		}
		case EQuestSpecialState.LockByFocusMode:
			text2 = ConfigMultiTextLang.GetLocalTextNew("Task_Focus_Tips01", (string)null) ?? "Task_Focus_Tips01";
			text3 = ConfigCommonParamById.GetStringConfig("TaskUnableColor") ?? "";
			break;
		case EQuestSpecialState.ActivityGuideQuest:
		case EQuestSpecialState.ActivityQuest:
			IsNeedCountDown = true;
			UpdateCountDownText(quest.Id, bSendEvent: false);
			text3 = ConfigCommonParamById.GetStringConfig("TaskCountDownColor") ?? "";
			break;
		}
		if (text3 != null && !StringUtils.IsBlank(text3))
		{
			FColor color = FColor.FromHex(text3);
			((UUIItem)text).SetColor(color);
		}
		if (text2 != null && !StringUtils.IsBlank(text2))
		{
			text.SetText(text2, true);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void UpdateCountDownText(int questId, bool bSendEvent)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (!IsNeedCountDown)
		{
			return;
		}
		if (QuestNewModel.Instance.GetQuest(QuestId) == null)
		{
			if (bSendEvent)
			{
				EventSystem.Instance.Emit(EEventName.ActivityQuestCountdownEnd, questId);
				IsNeedCountDown = false;
			}
			return;
		}
		UUIText text = GetText(10);
		int num = 0;
		num = QuestNewModel.Instance.GetQuestBindingActivityId(questId);
		ActivityBaseData activityById;
		if (num == 0)
		{
			num = QuestNewModel.Instance.GetQuestActivityId(questId);
			activityById = ActivityModel.Instance.GetActivityById(num);
			if (activityById == null || !QuestNewModel.Instance.GetQuestShowQuestLeftTime(questId))
			{
				((UUIItem)text).SetUIActive(false);
				return;
			}
			goto IL_00bd;
		}
		activityById = ActivityModel.Instance.GetActivityById(num);
		if (activityById != null)
		{
			ref Nullable localConfig = ref activityById.LocalConfig;
			if (localConfig.HasValue)
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				if (valueOrDefault.IfShowQuestLeftTime)
				{
					goto IL_00bd;
				}
			}
		}
		((UUIItem)text).SetUIActive(false);
		return;
		IL_00bd:
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		if (localTextNew == null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else if (!activityById.CheckIfInOpenTime())
		{
			if (bSendEvent)
			{
				EventSystem.Instance.Emit(EEventName.ActivityQuestCountdownEnd, questId);
				IsNeedCountDown = false;
			}
		}
		else if (activityById.EndOpenTime == 0L)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			double remainTime = (double)activityById.EndOpenTime - serverTime;
			string activityGuideQuestRemainTimeText = QuestNewModel.Instance.GetActivityGuideQuestRemainTimeText(remainTime, localTextNew);
			text.SetText(activityGuideQuestRemainTimeText, true);
		}
	}

	private void SetQuestTag(Quest quest)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		UUIItem questTagRoot = GetItem(11);
		if (questTagRoot == null)
		{
			return;
		}
		int num = (IsOnlineDisabledByQuestId(QuestId) ? 9 : quest.TagId);
		if (num == 0)
		{
			questTagRoot.SetUIActive(false);
			return;
		}
		Nullable questTagConfig = ConfigQuestTagById.GetConfig(num, true);
		if (!questTagConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("questId", quest.Id);
			buffer[1] = ("TagId", num);
			instance.Error((ELogModule)106, (ELogAuthor)19, "找不到任务标签配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UUIText tagText = GetText(13);
		UUIText val = tagText;
		if (val != null)
		{
			val.SetText("", true);
		}
		UUISprite sprite = GetSprite(12);
		QuestTag value;
		if (sprite != null)
		{
			value = questTagConfig.Value;
			string bgSpritePath = value.BgSpritePath;
			value = questTagConfig.Value;
			SetSpriteByPath(bgSpritePath, sprite, value.UseOriginalSize, null, (bool success) =>
			{
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000e: Unknown result type (might be due to invalid IL or missing references)
				if (success)
				{
					QuestTag value2 = questTagConfig.Value;
					if (value2.UseOriginalSize)
					{
						DoSetTextAndShow();
					}
				}
			});
		}
		value = questTagConfig.Value;
		if (!value.UseOriginalSize)
		{
			DoSetTextAndShow();
		}
		void DoSetTextAndShow()
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (tagText != null)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText uiText = tagText;
				QuestTag value2 = questTagConfig.Value;
				instance2.SetLocalTextNew(uiText, value2.Text);
				((UUIItem)tagText).SetUIActive(true);
			}
			questTagRoot.SetUIActive(true);
		}
	}

	private bool IsOnlineDisabledByQuestId(int questId)
	{
		IReadOnlyDictionary<DisableOnlineSource, EDisableOnlineType> onlineDisabledSource = OnlineModel.Instance.GetOnlineDisabledSource();
		if (onlineDisabledSource == null)
		{
			return false;
		}
		foreach (var (disableOnlineSource2, _) in onlineDisabledSource)
		{
			if (disableOnlineSource2.Type == EDisableOnlineType.NonOnlineQuest && disableOnlineSource2.TreeId == questId)
			{
				return true;
			}
		}
		return false;
	}

	public void SetSelected(bool value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(value ? 1 : 0);
		GetExtendToggle(4).SetToggleState(val, false, false, false);
		if (value)
		{
			ClickHandle();
		}
		RefreshYellowItemShowState(val);
	}

	private void RefreshYellowItemShowState(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		UUIItem item = GetItem(7);
		if ((int)state == 1)
		{
			if (QuestId != QuestNewModel.Instance.GetCurTrackedQuest()?.Id)
			{
				item.SetUIActive(true);
			}
			else
			{
				item.SetUIActive(false);
			}
			UUISprite sprite = GetSprite(1);
			if (item != null)
			{
				UUIItem parentAsUIItem = item.GetParentAsUIItem();
				if (parentAsUIItem != null)
				{
					parentAsUIItem.SetUIActive(!((UUIItem)sprite).bIsUIActive);
				}
			}
		}
		else
		{
			item.SetUIActive(false);
		}
	}

	public void SetNotAllowNoneSelect()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		UUIExtendToggle extendToggle = GetExtendToggle(4);
		UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
		if (val != null)
		{
			val.SetRaycastTarget((int)extendToggle.ToggleState != 1);
		}
	}

	private void ClickHandle()
	{
		EventSystem.Instance.Emit(EEventName.UpdateQuestDetails, QuestId, p2: true);
	}

	public UUIItem GetTaskToggleItem()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(4)).RootUIComp);
	}

	protected override void OnBeforeDestroy()
	{
	}
}
