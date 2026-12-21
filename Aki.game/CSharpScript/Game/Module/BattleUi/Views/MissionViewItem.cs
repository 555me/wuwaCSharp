using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionViewItem : BattleChildView
{
	private enum EChildComponentType
	{
		Icon,
		ParentStep,
		ShortcutKeyText,
		ShortcutKeyButton,
		CompleteItem,
		ProcessItem,
		CompleteQuestName,
		StartNiagara,
		TotalTitleText,
		TotalTitleTextNode,
		ShortcutKeyMobileSprite,
		ShortcutKeyRoot,
		HardBattleModeTipsItem,
		HardBattleModeInDungeonTipsItem
	}

	private enum EProcessType
	{
		Show,
		Hide
	}

	private class ShortcutKeyControllerImpl
	{
		private MissionViewItem? Owner;

		private EMissionItemView ViewType;

		public UUIItem? ShortcutKeyRoot;

		public UUISprite? ShortcutKeySprite;

		public UUIText? ShortcutTextComp;

		private EActiveNodeShortcutShow CurShortcutType;

		private QueryNearestTeleporterResult? QueryResult;

		private bool IsRequesting;

		public IMissionItemViewShowData? ShowData => BattleUiModel.Instance.GetMissionViewData(ViewType);

		public void Init(MissionViewItem owner, EMissionItemView viewType, UUIItem shortcutKeyRoot, UUISprite shortcutKeySprite, UUIText shortcutTextComp)
		{
			Owner = owner;
			ViewType = viewType;
			ShortcutKeyRoot = shortcutKeyRoot;
			ShortcutKeySprite = shortcutKeySprite;
			ShortcutTextComp = shortcutTextComp;
		}

		public void OnPanelShow()
		{
			UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
		}

		public void OnPanelHide()
		{
			SetUpShortcutKeyByType(EActiveNodeShortcutShow.None);
		}

		public void OnProcessStart()
		{
			SetUpShortcutKeyByType(EActiveNodeShortcutShow.None);
		}

		public void OnProcessEnd()
		{
			UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
		}

		public void Dispose()
		{
			InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
			InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
		}

		private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
		{
			if (actionType == InputDistributeDefine.EActionType.Release)
			{
				OnShortcutKeyClick();
			}
		}

		public void UpdateShortcutButton(EInputControllerType last = (EInputControllerType)0, EInputControllerType now = (EInputControllerType)0)
		{
			UpdateCurShortcutType();
			SetUpShortcutKeyByType(CurShortcutType);
		}

		private void UpdateCurShortcutType()
		{
			CurShortcutType = EActiveNodeShortcutShow.None;
			IMissionItemViewShowData? showData = ShowData;
			if (showData != null && showData.DataSource == EMissionItemViewDataSource.BehaviorTree)
			{
				BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
				if (behaviorTree != null)
				{
					CurShortcutType = behaviorTree.GetCurrentNodeShortcutShow();
				}
			}
		}

		private void SetUpShortcutKeyByType(EActiveNodeShortcutShow type)
		{
			BaseBehaviorTree baseBehaviorTree = null;
			IMissionItemViewShowData? showData = ShowData;
			if (showData != null && showData.DataSource == EMissionItemViewDataSource.BehaviorTree)
			{
				baseBehaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
			}
			switch (type)
			{
			case EActiveNodeShortcutShow.None:
				InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				ShortcutKeyRoot.SetUIActive(false);
				break;
			case EActiveNodeShortcutShow.GiveUp:
			{
				string text3 = baseBehaviorTree.GetGiveUpText();
				if (string.IsNullOrEmpty(text3))
				{
					text3 = TextConfig.Instance.GetTextById("GeneralLogicTreeGiveUp");
				}
				if (Info.Instance.IsInKeyBoard())
				{
					InputActionBinding actionBinding2 = InputSettingsManager.Instance.GetActionBinding("玩法放弃");
					if (actionBinding2 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						break;
					}
					InputKey pcKey2 = actionBinding2.GetPcKey();
					if (pcKey2 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"玩法放弃")));
						break;
					}
					string text4 = "<texture=" + pcKey2.GetKeyIconPath() + "/>" + text3;
					ShortcutTextComp.SetText(text4, true);
				}
				else if (Info.Instance.IsInGamepad())
				{
					string text5 = GetGamepadShortcutString("玩法放弃", text3) ?? text3;
					ShortcutTextComp.SetText(text5, true);
				}
				else
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("FightMissionStop");
					string text6 = "<texture=" + resourcePath + "/>" + text3;
					ShortcutTextComp.SetText(text6, true);
				}
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				ShortcutKeyRoot.SetUIActive(true);
				InputDistributeController.Instance.UnBindAction("玩法放弃", OnInputAction);
				InputDistributeController.Instance.BindAction("玩法放弃", OnInputAction);
				break;
			}
			case EActiveNodeShortcutShow.ChallengeAgain:
			{
				string text13 = baseBehaviorTree.GetGiveUpText();
				if (string.IsNullOrEmpty(text13))
				{
					text13 = TextConfig.Instance.GetTextById("ChallengeAgain");
				}
				if (Info.Instance.IsInKeyBoard())
				{
					InputActionBinding actionBinding6 = InputSettingsManager.Instance.GetActionBinding("重新挑战");
					if (actionBinding6 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						break;
					}
					InputKey pcKey6 = actionBinding6.GetPcKey();
					if (pcKey6 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"重新挑战")));
						break;
					}
					string text14 = "<texture=" + pcKey6.GetKeyIconPath() + "/>" + text13;
					ShortcutTextComp.SetText(text14, true);
				}
				else if (Info.Instance.IsInGamepad())
				{
					string text15 = GetGamepadShortcutString("重新挑战", text13) ?? text13;
					ShortcutTextComp.SetText(text15, true);
				}
				else
				{
					string text16 = TextConfig.Instance.GetTextById("ChallengeAgain_mobile") ?? text13;
					ShortcutTextComp.SetText(text16, true);
				}
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.Communicate:
			{
				InputActionBinding actionBinding9 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding9 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string textById = TextConfig.Instance.GetTextById("QuestCommunicateCallback");
				string text22 = textById;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey9 = actionBinding9.GetPcKey();
					if (pcKey9 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath7 = pcKey9.GetKeyIconPath();
					text22 = "<texture=" + keyIconPath7 + "/>" + textById;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text22 = GetGamepadShortcutString("任务追踪", textById) ?? textById;
				}
				ShortcutTextComp.SetText(text22, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.TrackTarget:
				if (RefreshTrackTarget())
				{
					InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
					InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				}
				else
				{
					ShortcutKeyRoot.SetUIActive(false);
				}
				break;
			case EActiveNodeShortcutShow.PhoneMessage:
			{
				InputActionBinding actionBinding10 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding10 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text23 = TextConfig.Instance.GetTextById("QuestTrack_ReadMessage") ?? string.Empty;
				string text24 = text23;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey10 = actionBinding10.GetPcKey();
					if (pcKey10 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath8 = pcKey10.GetKeyIconPath();
					text24 = "<texture=" + keyIconPath8 + "/>" + text23;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text24 = GetGamepadShortcutString("任务追踪", text23) ?? text23;
				}
				ShortcutTextComp.SetText(text24, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.FastReturn:
			{
				InputActionBinding actionBinding8 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding8 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)75, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				FastReturnResolved fastReturnResolved = FastReturnUtil.Resolve(baseBehaviorTree);
				string id = ((fastReturnResolved?.TrackReturnDungeon != null) ? "QuestTrack_DungeonQuickReturn" : "QuestTrack_QuestQuickReturn");
				string text19 = TextConfig.Instance.GetTextById(id) ?? "快速返回";
				string text20 = ((!string.IsNullOrEmpty(fastReturnResolved?.TidTip)) ? (PublicUtil.Instance.GetConfigTextByKey(fastReturnResolved.TidTip) ?? text19) : text19);
				string text21 = text20;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey8 = actionBinding8.GetPcKey();
					if (pcKey8 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)75, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath6 = pcKey8.GetKeyIconPath();
					text21 = "<texture=" + keyIconPath6 + "/>" + text20;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text21 = GetGamepadShortcutString("任务追踪", text20) ?? text20;
				}
				ShortcutTextComp.SetText(text21, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.QuestMultiLineView:
			{
				InputActionBinding actionBinding4 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding4 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text9 = TextConfig.Instance.GetTextById("QuestBranch_Track") ?? "查看分线";
				string text10 = text9;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey4 = actionBinding4.GetPcKey();
					if (pcKey4 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath3 = pcKey4.GetKeyIconPath();
					text10 = "<texture=" + keyIconPath3 + "/>" + text9;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text10 = GetGamepadShortcutString("任务追踪", text9) ?? text9;
				}
				ShortcutTextComp.SetText(text10, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.SheriffAnomalyProgress:
			{
				InputActionBinding actionBinding7 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding7 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)108, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text17 = TextConfig.Instance.GetMultiTextByKey("Sheriff_HudDesc_2") ?? "查看案情进展";
				string text18 = text17;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey7 = actionBinding7.GetPcKey();
					if (pcKey7 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)108, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath5 = pcKey7.GetKeyIconPath();
					text18 = "<texture=" + keyIconPath5 + "/>" + text17;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text18 = GetGamepadShortcutString("任务追踪", text17) ?? text17;
				}
				ShortcutTextComp.SetText(text18, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.SheriffReasoningBoard:
			{
				InputActionBinding actionBinding5 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding5 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)78, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text11 = TextConfig.Instance.GetMultiTextByKey("Sheriff_HudDesc_3") ?? string.Empty;
				string text12 = text11;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey5 = actionBinding5.GetPcKey();
					if (pcKey5 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)78, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath4 = pcKey5.GetKeyIconPath();
					text12 = "<texture=" + keyIconPath4 + "/>" + text11;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text12 = GetGamepadShortcutString("任务追踪", text11) ?? text11;
				}
				ShortcutTextComp.SetText(text12, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.SheriffMainBoard:
			{
				InputActionBinding actionBinding3 = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding3 == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)88, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text7 = TextConfig.Instance.GetMultiTextByKey("Inference_Desc_34") ?? "进入明慎台";
				string text8 = text7;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey3 = actionBinding3.GetPcKey();
					if (pcKey3 == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)88, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath2 = pcKey3.GetKeyIconPath();
					text8 = "<texture=" + keyIconPath2 + "/>" + text7;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text8 = GetGamepadShortcutString("任务追踪", text7) ?? text7;
				}
				ShortcutTextComp.SetText(text8, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			case EActiveNodeShortcutShow.SheriffClueDetail:
			{
				InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("任务追踪");
				if (actionBinding == null)
				{
					ShortcutKeyRoot.SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)78, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					break;
				}
				InputDistributeController.Instance.UnBindAction("任务追踪", OnInputAction);
				InputDistributeController.Instance.BindAction("任务追踪", OnInputAction);
				string text = TextConfig.Instance.GetMultiTextByKey("Inference_Desc_35") ?? string.Empty;
				string text2 = text;
				if (Info.Instance.IsInKeyBoard())
				{
					InputKey pcKey = actionBinding.GetPcKey();
					if (pcKey == null)
					{
						ShortcutKeyRoot.SetUIActive(false);
						Log.Instance.Error((ELogModule)157, (ELogAuthor)88, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
						break;
					}
					string keyIconPath = pcKey.GetKeyIconPath();
					text2 = "<texture=" + keyIconPath + "/>" + text;
				}
				else if (Info.Instance.IsInGamepad())
				{
					text2 = GetGamepadShortcutString("任务追踪", text) ?? text;
				}
				ShortcutTextComp.SetText(text2, true);
				((UUIItem)ShortcutTextComp).SetAlpha(1f);
				((UUIItem)ShortcutTextComp).SetUIActive(true);
				ShortcutKeyRoot.SetUIActive(true);
				((UUIItem)ShortcutKeySprite).SetUIActive(false);
				break;
			}
			}
		}

		public void UpdateTrackTargetShortcutKey()
		{
			RefreshTrackTarget();
		}

		public void RefreshFastReturnShortcutKey()
		{
			if (ShowData == null || ShowData.DataSource != EMissionItemViewDataSource.BehaviorTree)
			{
				return;
			}
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
			if (behaviorTree != null)
			{
				bool flag = FastReturnUtil.Resolve(behaviorTree) != null;
				bool flag2 = CurShortcutType == EActiveNodeShortcutShow.FastReturn;
				if (flag != flag2)
				{
					UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
				}
			}
		}

		private bool RefreshTrackTarget()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected I4, but got Unknown
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Invalid comparison between Unknown and I4
			if (CurShortcutType != EActiveNodeShortcutShow.TrackTarget)
			{
				return false;
			}
			InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("任务追踪");
			if (actionBinding == null)
			{
				ShortcutKeyRoot.SetUIActive(false);
				Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "找不到actionBinding配置", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
				return false;
			}
			if (ShowData == null || ShowData.DataSource != EMissionItemViewDataSource.BehaviorTree)
			{
				return false;
			}
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
			if (behaviorTree == null)
			{
				return false;
			}
			int closestMapMarkId = behaviorTree.GetClosestMapMarkId();
			Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			if (playerLocation == null)
			{
				return false;
			}
			QueryResult = MapModel.Instance.QueryNearestTeleporter(closestMapMarkId, EMarkType.Quest, playerLocation);
			bool flag = QueryResult.Info == null;
			string text = string.Empty;
			EInputControllerMainType inputControllerMainType = Info.Instance.InputControllerMainType;
			switch (inputControllerMainType - 1)
			{
			case 0:
			{
				InputKey pcKey = actionBinding.GetPcKey();
				if (pcKey == null)
				{
					((UUIItem)ShortcutTextComp).SetUIActive(false);
					Log.Instance.Error((ELogModule)157, (ELogAuthor)19, "pcKey为空", new ReadOnlySpan<(string, object)>(("actionMapping", (object)"任务追踪")));
					return false;
				}
				string keyIconPath = pcKey.GetKeyIconPath();
				string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(flag ? "FastTravel_CurrentLocationIsCloser" : "FastTravel_ClickToFastTravel");
				text = "<texture=" + keyIconPath + "/>" + multiTextByKey2;
				break;
			}
			case 1:
			{
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(flag ? "FastTravel_CurrentLocationIsCloser" : "FastTravel_ClickToFastTravel");
				text = GetGamepadShortcutString("任务追踪", multiTextByKey) ?? multiTextByKey;
				break;
			}
			case 2:
				text = TextConfig.Instance.GetMultiTextByKey(flag ? "FastTravel_CurrentLocationIsCloser" : "FastTravel_ClickToFastTravel_Mobile");
				break;
			}
			ShortcutTextComp.SetText(text, true);
			((UUIItem)ShortcutTextComp).SetAlpha(1f);
			((UUIItem)ShortcutTextComp).SetUIActive(true);
			ShortcutKeyRoot.SetUIActive(true);
			((UUIItem)ShortcutKeySprite).SetUIActive((int)Info.Instance.InputControllerMainType == 3);
			return true;
		}

		private string? GetGamepadShortcutString(string actionName, string sourceString)
		{
			InputCombinationActionBinding combinationActionBindingByActionName = InputSettingsManager.Instance.GetCombinationActionBindingByActionName(actionName);
			if (combinationActionBindingByActionName == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			combinationActionBindingByActionName.GetCurrentPlatformKeyNameMap(dictionary);
			string value = actionName;
			string value2 = actionName;
			using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					var (key, key2) = enumerator.Current;
					InputKey key3 = InputSettings.Instance.GetKey(key);
					InputKey key4 = InputSettings.Instance.GetKey(key2);
					if (key3 != null)
					{
						value = key3.GetKeyIconPath();
					}
					if (key4 != null)
					{
						value2 = key4.GetKeyIconPath();
					}
				}
			}
			return $"<texture={value}/>+<texture={value2}/>{sourceString}";
		}

		public void OnShortcutKeyClick()
		{
			if (Owner == null || !Owner.CheckVisible() || ShowData == null || ShowData.DataSource != EMissionItemViewDataSource.BehaviorTree || IsRequesting)
			{
				return;
			}
			IsRequesting = true;
			BaseBehaviorTree tree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
			if (tree == null)
			{
				return;
			}
			switch (CurShortcutType)
			{
			case EActiveNodeShortcutShow.GiveUp:
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PlayEnd)
				{
					CustomContentText = tree.GetGiveUpConfirmText()
				};
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("TreeConfigId", tree.TreeConfigId);
				buffer[1] = ("TreeIncId", tree.TreeIncId);
				buffer[2] = ("ConfigId", (int)confirmBoxDataNew.ConfigId);
				buffer[3] = ("CustomContentText", confirmBoxDataNew.CustomContentText);
				instance.Info((ELogModule)195, (ELogAuthor)96, "[GiveUpConfirm] 任务栏请求打开主动放弃确认框", (ReadOnlySpan<(string, object)>)buffer);
				confirmBoxDataNew.SetCloseFunction(() =>
				{
					if (tree.ContainTag(EBehaviorTreeTag.RollbackWaiting))
					{
						EventSystem.Instance.EmitWithTarget(tree.GetBlackBoard(), EEventName.GeneralLogicTreeRollbackWaitingUpdate);
					}
				});
				confirmBoxDataNew.FunctionMap[0] = () =>
				{
					IsRequesting = false;
				};
				confirmBoxDataNew.FunctionMap[1] = () =>
				{
					IsRequesting = false;
				};
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					if (ShowData == null || tree.ContainTag(EBehaviorTreeTag.RollbackWaiting))
					{
						IsRequesting = false;
					}
					else
					{
						GeneralLogicTreeController.Instance.RequestGiveUp(ShowData.Id, (bool _) =>
						{
							IsRequesting = false;
						});
					}
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				break;
			}
			case EActiveNodeShortcutShow.Communicate:
			{
				int? currentCommunicateId = tree.GetBlackBoard().GetCurrentCommunicateId();
				if (currentCommunicateId.HasValue)
				{
					EventSystem.Instance.Emit(EEventName.CommunicateAgain, currentCommunicateId.Value);
					UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
					IsRequesting = false;
				}
				break;
			}
			case EActiveNodeShortcutShow.ChallengeAgain:
				EventSystem.Instance.Emit(EEventName.ChallengeAgain, "重新挑战");
				UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
				IsRequesting = false;
				break;
			case EActiveNodeShortcutShow.TrackTarget:
				if (QueryResult != null && QueryResult.Info != null)
				{
					WorldMapController.Instance.FocusNearestTargetOnWorldMap(QueryResult);
					IsRequesting = false;
				}
				break;
			case EActiveNodeShortcutShow.PhoneMessage:
			{
				ITrackCustomBoard val5 = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id)?.GetCurrentNodeCustomTrackBoard();
				if (val5 != null)
				{
					QuestUtil.Instance.HandleTrackCustomBoard(val5, isFromHotKey: true);
				}
				IsRequesting = false;
				break;
			}
			case EActiveNodeShortcutShow.FastReturn:
			{
				BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id);
				FastReturnResolved fastReturnResolved = FastReturnUtil.Resolve(behaviorTree);
				if (behaviorTree != null && fastReturnResolved != null)
				{
					FastReturnUtil.Trigger(behaviorTree, fastReturnResolved, isFromWorldMap: false, () =>
					{
						IsRequesting = false;
					});
				}
				else
				{
					IsRequesting = false;
				}
				break;
			}
			case EActiveNodeShortcutShow.QuestMultiLineView:
			{
				ITrackCustomBoard val2 = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id)?.GetCurrentNodeCustomTrackBoard();
				if (val2 != null)
				{
					QuestUtil.Instance.HandleTrackCustomBoard(val2, isFromHotKey: true);
				}
				IsRequesting = false;
				break;
			}
			case EActiveNodeShortcutShow.SheriffAnomalyProgress:
			{
				ITrackCustomBoard val3 = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id)?.GetCurrentNodeCustomTrackBoard();
				if (val3 != null)
				{
					QuestUtil.Instance.HandleTrackCustomBoard(val3, isFromHotKey: true);
				}
				IsRequesting = false;
				break;
			}
			case EActiveNodeShortcutShow.SheriffReasoningBoard:
			{
				ITrackCustomBoard val4 = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id)?.GetCurrentNodeCustomTrackBoard();
				if (val4 != null)
				{
					QuestUtil.Instance.HandleTrackCustomBoard(val4, isFromHotKey: true);
				}
				IsRequesting = false;
				break;
			}
			case EActiveNodeShortcutShow.SheriffMainBoard:
				SheriffController.Instance.OpenSheriffMap(new SheriffMapPanelParam
				{
					OnPanelOpened = () =>
					{
						IsRequesting = false;
					}
				});
				break;
			case EActiveNodeShortcutShow.SheriffClueDetail:
			{
				ITrackCustomBoard val = GeneralLogicTreeModel.Instance.GetBehaviorTree(ShowData.Id)?.GetCurrentNodeCustomTrackBoard();
				if (val != null)
				{
					QuestUtil.Instance.HandleTrackCustomBoard(val, isFromHotKey: true);
				}
				IsRequesting = false;
				break;
			}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChildStepConditionIndexChange_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		public int stepId;

		public int? curConditionTextIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = missionViewItem.MissionPanelStep.ChildStepConditionIndexChange(stepId, curConditionTextIndex);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChildStepConditionIndexChange_003Ed__56>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndShow_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		public int processId;

		public ETreeTextExpressReason? reason;

		public bool bSkipAnim;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				UniTask val3;
				switch (num)
				{
				default:
					if (BattleUiModel.Instance.IsShowingMissionViewItems != null)
					{
						BattleUiModel.Instance.IsShowingMissionViewItems[missionViewItem.ViewType] = false;
					}
					if (missionViewItem.IsShowOrShowing)
					{
						missionViewItem.CurProcessId = processId;
						missionViewItem.ShortcutKeyController.OnProcessStart();
						if (reason == ETreeTextExpressReason.QuestFinished)
						{
							missionViewItem.SetCompleteQuestName();
							missionViewItem.ProcessItem.SetUIActive(false);
							missionViewItem.CompleteItem.SetUIActive(true);
							missionViewItem.QuestFinishSequencePlayer.PlayLevelSequenceByName("Start");
							missionViewItem.QuestFinishStartPromise = new CustomPromise<bool>();
							if (bSkipAnim)
							{
								missionViewItem.QuestFinishSequencePlayer.EndSequenceLastFrame("Start");
							}
							val = missionViewItem.QuestFinishStartPromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__55>(ref val, ref this);
								return;
							}
							goto IL_0144;
						}
						missionViewItem.TotalTitleSequencePlayer.PlayLevelSequenceByName("Close");
						missionViewItem.TotalSequenceClosePromise = new CustomPromise<bool>();
						if (bSkipAnim)
						{
							missionViewItem.TotalTitleSequencePlayer.EndSequenceLastFrame("Close");
						}
						val = missionViewItem.TotalSequenceClosePromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__55>(ref val, ref this);
							return;
						}
						goto IL_02ad;
					}
					missionViewItem.SetShowData();
					result = true;
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ea;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ad;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0315;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0374;
					}
					IL_0315:
					val2.GetResult();
					val = missionViewItem.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0374;
					IL_01ea:
					val.GetResult();
					missionViewItem.ProcessItem.SetUIActive(true);
					missionViewItem.CompleteItem.SetUIActive(false);
					break;
					IL_02ad:
					val.GetResult();
					val3 = missionViewItem.MissionPanelStep.OnReset();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndShow_003Ed__55>(ref val2, ref this);
						return;
					}
					goto IL_0315;
					IL_0144:
					val.GetResult();
					missionViewItem.QuestFinishSequencePlayer.PlayLevelSequenceByName("Close");
					missionViewItem.QuestFinishClosePromise = new CustomPromise<bool>();
					if (bSkipAnim)
					{
						missionViewItem.QuestFinishSequencePlayer.EndSequenceLastFrame("Close");
					}
					val = missionViewItem.QuestFinishClosePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEndShow_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_01ea;
					IL_0374:
					val.GetResult();
					break;
				}
				missionViewItem.CurProcessId = 0;
				missionViewItem.ShortcutKeyController.OnProcessEnd();
				missionViewItem.SetShowData();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFishingEntrustNavigation_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					UniTask val2 = missionViewItem.FishingEntrustNavigationItem.CreateByResourceIdAsync("UiItem_MissionNavigation", missionViewItem.GetItem(9));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFishingEntrustNavigation_003Ed__29>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = missionViewItem.FishingEntrustNavigationItem.HideAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitFishingEntrustNavigation_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_00e6;
				IL_00e6:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitMissionPanelStep_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = missionViewItem.GetItem(1);
					missionViewItem.MissionPanelStep = new MissionPanelStep(missionViewItem.ViewType, -1);
					UniTask val = missionViewItem.MissionPanelStep.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), EStepReferenceSource.MissionPanel);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMissionPanelStep_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e7;
					}
					missionViewItem.ViewType = (EMissionItemView)missionViewItem.OpenParam;
					missionViewItem.InitRegistryComponentsState();
					missionViewItem.InitController();
					val2 = missionViewItem.InitMissionPanelStep();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = missionViewItem.InitFishingEntrustNavigation();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_00e7;
				IL_00e7:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnLogicTreeUpdateShow_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IMissionItemViewShowData showData;

		public MissionViewItem _003C_003E4__this;

		public int processId;

		public bool bSkipAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0066;
				}
				if (!(showData is BehaviorTreeViewShowData) || GeneralLogicTreeModel.Instance.GetBehaviorTree(showData.Id) != null)
				{
					missionViewItem.CurProcessId = processId;
					missionViewItem.ShortcutKeyController.OnProcessStart();
					goto IL_0066;
				}
				missionViewItem.SetShowData(showData);
				result = true;
				goto end_IL_000e;
				IL_0066:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						missionViewItem.MissionPanelStep.Update();
						UniTask val = missionViewItem.MissionPanelStep.ExecuteSequenceOnUpdate(showData, missionViewItem.UpdateSelfData, bSkipAnim);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnLogicTreeUpdateShow_003Ed__54>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						missionViewItem.CurProcessId = 0;
						missionViewItem.ShortcutKeyController.OnProcessEnd();
					}
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartShow_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MissionViewItem _003C_003E4__this;

		public int processId;

		public IMissionItemViewShowData showData;

		public bool bSkipAnim;

		private bool _003CskipAnim_003E5__2;

		private bool _003CbPlayStepSeqAfterTotalSequence_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_0396: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Expected Obj, but got Unknown
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MissionViewItem missionViewItem = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				UUIItem? processItem;
				List<UniTask> list;
				switch (num)
				{
				default:
				{
					Dictionary<EMissionItemView, bool>? isShowingMissionViewItems = BattleUiModel.Instance.IsShowingMissionViewItems;
					if (isShowingMissionViewItems != null && isShowingMissionViewItems.GetValueOrDefault(missionViewItem.ViewType) && missionViewItem.MissionPanelStep != null)
					{
						val3 = missionViewItem.MissionPanelStep.OnReset();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartShow_003Ed__53>(ref val, ref this);
							return;
						}
						goto IL_00b7;
					}
					goto IL_00be;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0198;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0286;
				case 4:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0327;
				case 5:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03b2;
				case 6:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0423;
				case 7:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04de;
					}
					IL_0327:
					val2.GetResult();
					missionViewItem.TotalSequenceStartPromise = new CustomPromise<bool>();
					if (_003CskipAnim_003E5__2)
					{
						missionViewItem.TotalTitleSequencePlayer.EndSequenceLastFrame("Start");
					}
					val2 = missionViewItem.TotalSequenceStartPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__53>(ref val2, ref this);
						return;
					}
					goto IL_03b2;
					IL_0286:
					val2.GetResult();
					processItem = missionViewItem.ProcessItem;
					if (processItem != null)
					{
						processItem.SetUIActive(true);
					}
					missionViewItem.TotalTitleSequencePlayer.PlayLevelSequenceByName("Start");
					if (_003CbPlayStepSeqAfterTotalSequence_003E5__3)
					{
						val2 = missionViewItem.MissionPanelStep.HideAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__53>(ref val2, ref this);
							return;
						}
						goto IL_0327;
					}
					list = new List<UniTask>();
					missionViewItem.TotalSequenceStartPromise = new CustomPromise<bool>();
					if (_003CskipAnim_003E5__2)
					{
						missionViewItem.TotalTitleSequencePlayer.EndSequenceLastFrame("Start");
					}
					list.Add(UniTask<bool>.op_Implicit(missionViewItem.TotalSequenceStartPromise.Promise));
					list.Add(missionViewItem.MissionPanelStep.StartShow(showData, _003CskipAnim_003E5__2));
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartShow_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_04de;
					IL_0198:
					val2.GetResult();
					goto IL_020a;
					IL_03b2:
					val2.GetResult();
					val3 = missionViewItem.MissionPanelStep.StartShow(showData, _003CskipAnim_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartShow_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0423;
					IL_00b7:
					val.GetResult();
					goto IL_00be;
					IL_00be:
					if (BattleUiModel.Instance.IsShowingMissionViewItems != null)
					{
						BattleUiModel.Instance.IsShowingMissionViewItems[missionViewItem.ViewType] = true;
					}
					missionViewItem.CurProcessId = processId;
					missionViewItem.ShortcutKeyController.OnProcessStart();
					missionViewItem.UpdateSelfData(showData);
					_003CskipAnim_003E5__2 = bSkipAnim;
					if (!missionViewItem.CheckVisible())
					{
						_003CskipAnim_003E5__2 = true;
					}
					_003CbPlayStepSeqAfterTotalSequence_003E5__3 = missionViewItem.UpdateTotalTitleText();
					if (showData.DataSource == EMissionItemViewDataSource.FishingEntrust)
					{
						val2 = missionViewItem.FishingEntrustNavigationItem.ShowAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__53>(ref val2, ref this);
							return;
						}
						goto IL_0198;
					}
					val2 = missionViewItem.FishingEntrustNavigationItem.HideAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__53>(ref val2, ref this);
						return;
					}
					goto IL_0202;
					IL_0202:
					val2.GetResult();
					goto IL_020a;
					IL_04de:
					val.GetResult();
					break;
					IL_0423:
					val.GetResult();
					break;
					IL_020a:
					if (!_003CskipAnim_003E5__2)
					{
						TimerSystem.GameplayTimeInstance.Next((TTimerAction)missionViewItem.SetNiagaraColor, (Stat)null, (string)null);
					}
					val2 = missionViewItem.ShowAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartShow_003Ed__53>(ref val2, ref this);
						return;
					}
					goto IL_0286;
				}
				missionViewItem.CurProcessId = 0;
				missionViewItem.ShortcutKeyController.OnProcessEnd();
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly ShortcutKeyControllerImpl ShortcutKeyController = new ShortcutKeyControllerImpl();

	private UUIItem? ProcessItem;

	private UUIItem? CompleteItem;

	protected LevelSequencePlayer? TotalTitleSequencePlayer;

	protected LevelSequencePlayer? QuestFinishSequencePlayer;

	private MissionPanelStep? MissionPanelStep;

	private readonly FishingEntrustNavigationItem FishingEntrustNavigationItem = new FishingEntrustNavigationItem();

	private int CurProcessId;

	private float CurTickTime;

	public EMissionItemView ViewType;

	private bool IsPanelShow;

	private bool LastStepShowState;

	private CustomPromise<bool>? TotalSequenceStartPromise;

	private CustomPromise<bool>? TotalSequenceClosePromise;

	private CustomPromise<bool>? QuestFinishStartPromise;

	private CustomPromise<bool>? QuestFinishClosePromise;

	private readonly Queue<EProcessType> MissionPanelStepVisibleProcessQueue = new Queue<EProcessType>(4);

	public long? ShowDataId => ShowData?.Id;

	public IMissionItemViewShowData? ShowData => BattleUiModel.Instance.GetMissionViewData(ViewType);

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnShortcutKeyClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitController()
	{
		ShortcutKeyController.Init(this, ViewType, GetItem(11), GetSprite(10), GetText(2));
	}

	private void InitRegistryComponentsState()
	{
		((UUIItem)GetText(2)).SetAlpha(1f);
		GetItem(1).SetUIActive(false);
		ProcessItem = GetItem(5);
		ProcessItem.SetUIActive(true);
		CompleteItem = GetItem(4);
		CompleteItem.SetUIActive(false);
		GetUiNiagara(7).SetNiagaraUIActive(true, false);
	}

	[AsyncStateMachine(typeof(_003CInitMissionPanelStep_003Ed__28))]
	private UniTask InitMissionPanelStep()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMissionPanelStep_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMissionPanelStep_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFishingEntrustNavigation_003Ed__29))]
	private UniTask InitFishingEntrustNavigation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFishingEntrustNavigation_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFishingEntrustNavigation_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetText(6).OnSelfLanguageChange.Bind((Action)SetCompleteQuestName);
		GetText(8).OnSelfLanguageChange.Bind((Action)UpdateTotalTitleText_ForBind);
		TotalTitleSequencePlayer = new LevelSequencePlayer(ProcessItem);
		TotalTitleSequencePlayer.BindSequenceCloseEvent(OnTotalTitleSequenceClose);
		QuestFinishSequencePlayer = new LevelSequencePlayer(CompleteItem);
		QuestFinishSequencePlayer.BindSequenceCloseEvent(OnFinishSequenceClose);
	}

	protected override void OnBeforeDestroy()
	{
		ShortcutKeyController.Dispose();
		MissionPanelStep?.Destroy();
		FishingEntrustNavigationItem.Destroy();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		TotalTitleSequencePlayer?.Clear();
		TotalTitleSequencePlayer = null;
	}

	public void OnPanelShow()
	{
		IsPanelShow = true;
		AddEvents();
		QuestFinishSequencePlayer.ResumeSequence();
		TotalTitleSequencePlayer.ResumeSequence();
		MissionPanelStepVisibleProcessQueue.Push(EProcessType.Show);
		ShortcutKeyController.OnPanelShow();
		UpdateTotalTitleText();
	}

	public void OnPanelHide()
	{
		IsPanelShow = false;
		RemoveEvents();
		QuestFinishSequencePlayer.PauseSequence();
		TotalTitleSequencePlayer.PauseSequence();
		MissionPanelStepVisibleProcessQueue.Push(EProcessType.Hide);
		ShortcutKeyController.OnPanelHide();
	}

	private void ProcessMissionPanelStepVisibleProcess()
	{
		if (MissionPanelStepVisibleProcessQueue.Empty)
		{
			return;
		}
		switch (MissionPanelStepVisibleProcessQueue.Pop())
		{
		case EProcessType.Show:
			if (LastStepShowState)
			{
				MissionPanelStep?.Show();
			}
			break;
		case EProcessType.Hide:
			LastStepShowState = MissionPanelStep.IsShowOrShowing;
			MissionPanelStep.Hide();
			break;
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeChildQuestNodeStatusChange, OnLogicTreeChildQuestNodeStatusChange);
		EventSystem.Instance.Add<GeneralContext, ChildQuestNodeProgress>(EEventName.OnLogicTreeNodeProgressChange, OnNodeProgressChanged);
		EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnLogicTreeNodeStatusChange);
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeAddTag, (Delegate)new Action<EBehaviorTreeTag>(OnGeneralLogicTreeCommunicateTagChange));
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeRemoveTag, (Delegate)new Action<EBehaviorTreeTag>(OnGeneralLogicTreeCommunicateTagChange));
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnForceRefresh));
		EventSystem.Instance.Add(EEventName.MissionPanelStepTitleAnimStart, (Delegate)new Action<long>(OnMissionPanelStepTitleAnimStart));
		EventSystem.Instance.Add(EEventName.MissionPanelStepTitleAnimEnd, (Delegate)new Action<long>(OnMissionPanelStepTitleAnimEnd));
		EventSystem.Instance.Add(EEventName.OnQuestStageNameChange, (Delegate)new Action<int>(OnQuestStageNameChange));
		if (!Info.Instance.IsInTouch())
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, ShortcutKeyController.UpdateShortcutButton);
			InputActionKeyChangeBatch.AddDisplayListener(OnActionKeyChanged);
			EventSystem.Instance.Add(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
		}
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(OnLogicTreeChildQuestNodeStatusChange));
		EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeProgressChange, (Delegate)new Action<GeneralContext, ChildQuestNodeProgress>(OnNodeProgressChanged));
		EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnLogicTreeNodeStatusChange));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeAddTag, (Delegate)new Action<EBehaviorTreeTag>(OnGeneralLogicTreeCommunicateTagChange));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeRemoveTag, (Delegate)new Action<EBehaviorTreeTag>(OnGeneralLogicTreeCommunicateTagChange));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeViewForceRefresh, (Delegate)new Action<long>(OnForceRefresh));
		EventSystem.Instance.Remove(EEventName.MissionPanelStepTitleAnimStart, (Delegate)new Action<long>(OnMissionPanelStepTitleAnimStart));
		EventSystem.Instance.Remove(EEventName.MissionPanelStepTitleAnimEnd, (Delegate)new Action<long>(OnMissionPanelStepTitleAnimEnd));
		EventSystem.Instance.Remove(EEventName.OnQuestStageNameChange, (Delegate)new Action<int>(OnQuestStageNameChange));
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, ShortcutKeyController.UpdateShortcutButton);
		InputActionKeyChangeBatch.RemoveDisplayListener(OnActionKeyChanged);
		EventSystem.Instance.Remove(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
	}

	private void OnActionKeyChanged(string actionName)
	{
		bool flag;
		switch (actionName)
		{
		case "任务追踪":
		case "玩法放弃":
		case "重新挑战":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			RefreshShortcutButtonForKeyChange();
		}
	}

	private void OnActionKeysChangedBatch(InputActionKeysChangedBatch batch)
	{
		if (batch.Contains("任务追踪") || batch.Contains("玩法放弃") || batch.Contains("重新挑战"))
		{
			RefreshShortcutButtonForKeyChange();
		}
	}

	private void RefreshShortcutButtonForKeyChange()
	{
		if (CurProcessId == 0 && CheckVisible())
		{
			ShortcutKeyController.UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
		}
	}

	private void OnShortcutKeyClick()
	{
		ShortcutKeyController.OnShortcutKeyClick();
	}

	private void OnLogicTreeChildQuestNodeStatusChange(GeneralContext context, ChildQuestNodeStatus _2, ChildQuestNodeStatus _3, ENodeStatusUpdateReason _4)
	{
		OnChildQuestNodeStatusChanged(context);
	}

	private void OnLogicTreeNodeStatusChange(GeneralContext context, NodeStatus _2, NodeStatus _3, ENodeStatusUpdateReason _4)
	{
		OnChildQuestNodeStatusChanged(context);
	}

	private void OnChildQuestNodeStatusChanged(GeneralContext context)
	{
		if (context is GeneralLogicTreeContext { TreeIncId: var treeIncId } && treeIncId == ShowDataId)
		{
			ShortcutKeyController.UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
		}
	}

	private void OnNodeProgressChanged(GeneralContext context, ChildQuestNodeProgress progress)
	{
		if (context is GeneralLogicTreeContext { TreeIncId: var treeIncId } && treeIncId == ShowDataId && CurProcessId == 0)
		{
			OnTickImp(0);
		}
	}

	private void OnGeneralLogicTreeCommunicateTagChange(EBehaviorTreeTag tag)
	{
		if (tag == EBehaviorTreeTag.CanCommunicateAgain)
		{
			ShortcutKeyController.UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
		}
	}

	private void OnMissionPanelStepTitleAnimStart(long id)
	{
		if (ShowDataId == id && !((UUIItem)GetText(8)).IsUIActiveSelf())
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
	}

	private void OnMissionPanelStepTitleAnimEnd(long id)
	{
		if (ShowDataId == id && !((UUIItem)GetText(8)).IsUIActiveSelf())
		{
			SetIcon();
		}
	}

	private void OnTotalTitleSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			CustomPromise<bool>? totalSequenceStartPromise = TotalSequenceStartPromise;
			if (totalSequenceStartPromise != null && totalSequenceStartPromise.IsPending)
			{
				TotalSequenceStartPromise.SetResult(true);
			}
		}
		else if (sequenceName == "Close")
		{
			CustomPromise<bool>? totalSequenceClosePromise = TotalSequenceClosePromise;
			if (totalSequenceClosePromise != null && totalSequenceClosePromise.IsPending)
			{
				TotalSequenceClosePromise.SetResult(true);
			}
		}
	}

	private void OnFinishSequenceClose(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			CustomPromise<bool>? questFinishStartPromise = QuestFinishStartPromise;
			if (questFinishStartPromise != null && questFinishStartPromise.IsPending)
			{
				QuestFinishStartPromise.SetResult(true);
			}
		}
		else if (sequenceName == "Close")
		{
			CustomPromise<bool>? questFinishClosePromise = QuestFinishClosePromise;
			if (questFinishClosePromise != null && questFinishClosePromise.IsPending)
			{
				QuestFinishClosePromise.SetResult(true);
			}
		}
	}

	private void UpdateSelfData(IMissionItemViewShowData showData)
	{
		SetShowData(showData);
		SetIcon();
		ShortcutKeyController.UpdateShortcutButton((EInputControllerType)0, (EInputControllerType)0);
	}

	private void SetShowData(IMissionItemViewShowData? showData = null)
	{
		BattleUiModel.Instance.SetMissionViewData(ViewType, showData);
	}

	private void SetIcon()
	{
		if (ShowData == null)
		{
			return;
		}
		int trackIconConfigId = ShowData.TrackIconConfigId;
		if (trackIconConfigId != 0)
		{
			UUISprite sprite = GetSprite(0);
			if (MissionViewStepTextUtil.CheckShowConfigEmpty(ShowData))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(QuestNewConfig.Instance.GetQuestTypeMark(trackIconConfigId), sprite, setSize: false);
		}
	}

	[AsyncStateMachine(typeof(_003CStartShow_003Ed__53))]
	public UniTask<bool> StartShow(int processId, IMissionItemViewShowData showData, bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartShow_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.processId = processId;
		obj.showData = showData;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartShow_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnLogicTreeUpdateShow_003Ed__54))]
	public UniTask<bool> OnLogicTreeUpdateShow(int processId, IMissionItemViewShowData showData, bool bSkipAnim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnLogicTreeUpdateShow_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.processId = processId;
		obj.showData = showData;
		obj.bSkipAnim = bSkipAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLogicTreeUpdateShow_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndShow_003Ed__55))]
	public UniTask<bool> EndShow(int processId, bool bSkipAnim, ETreeTextExpressReason? reason = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEndShow_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.processId = processId;
		obj.bSkipAnim = bSkipAnim;
		obj.reason = reason;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndShow_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CChildStepConditionIndexChange_003Ed__56))]
	public UniTask ChildStepConditionIndexChange(int stepId, int? curConditionTextIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChildStepConditionIndexChange_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj.curConditionTextIndex = curConditionTextIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChildStepConditionIndexChange_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnQuestStageNameChange(int questId)
	{
		UpdateTotalTitleText();
	}

	private void UpdateTotalTitleText_ForBind()
	{
		UpdateTotalTitleText();
	}

	private bool UpdateTotalTitleText()
	{
		RefreshHardBattleModeTips();
		UUIText text = GetText(8);
		UUIItem item = GetItem(9);
		string totalTitleText = GetTotalTitleText();
		text.SetText(totalTitleText, true);
		if (string.IsNullOrEmpty(totalTitleText))
		{
			((UUIItem)text).SetUIActive(false);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return false;
		}
		((UUIItem)text).SetUIActive(true);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		return true;
	}

	private void RefreshHardBattleModeTips()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		if (ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData)
		{
			if ((int)behaviorTreeViewShowData.BtType == 1)
			{
				IQuest? questConfig = instance.GetQuestConfig(behaviorTreeViewShowData.TreeConfigId);
				int num;
				if (questConfig == null)
				{
					num = 0;
				}
				else
				{
					IHardBattleModeSetting hardBattleModeSetting = questConfig.HardBattleModeSetting;
					num = ((((hardBattleModeSetting != null) ? hardBattleModeSetting.CanOpenHardBattleMode : ((bool?)null)) == true) ? 1 : 0);
				}
				bool flag = (byte)num != 0;
				UUIItem? item = GetItem(12);
				if (item != null)
				{
					item.SetUIActive(instance.IsHardBattleModeEnabled & flag);
				}
				UUIItem? item2 = GetItem(13);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				return;
			}
			if ((int)behaviorTreeViewShowData.BtType == 3)
			{
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
				int num2;
				if (!config.HasValue)
				{
					num2 = 0;
				}
				else
				{
					InstanceDungeon valueOrDefault = config.GetValueOrDefault();
					num2 = (valueOrDefault.BloodUnlock ? 1 : 0);
				}
				bool flag2 = (byte)num2 != 0;
				UUIItem? item3 = GetItem(12);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				UUIItem? item4 = GetItem(13);
				if (item4 != null)
				{
					item4.SetUIActive(instance.IsHardBattleModeEnabled & flag2);
				}
				return;
			}
		}
		UUIItem? item5 = GetItem(12);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(13);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
	}

	private string GetTotalTitleText()
	{
		if (ShowData == null || string.IsNullOrEmpty(ShowData.TitleTextKey))
		{
			return string.Empty;
		}
		return PublicUtil.Instance.GetConfigTextByKey(ShowData.TitleTextKey);
	}

	public void OnRefresh(float delta, int curProcessId)
	{
		ProcessMissionPanelStepVisibleProcess();
		if (IsPanelShow)
		{
			MissionPanelStep.OnTick(delta);
			if (CurTickTime > 1000f)
			{
				CurTickTime -= 1000f;
				OnTickImp(curProcessId);
			}
			CurTickTime += delta;
		}
	}

	private void OnTickImp(int curProcessId)
	{
		if (curProcessId != 0 && curProcessId == CurProcessId)
		{
			return;
		}
		if (!CheckVisible())
		{
			UUIItem? processItem = ProcessItem;
			if (processItem != null)
			{
				processItem.SetUIActive(false);
			}
			return;
		}
		MissionPanelStep.Update();
		ShortcutKeyController.UpdateTrackTargetShortcutKey();
		ShortcutKeyController.RefreshFastReturnShortcutKey();
		UUIItem? processItem2 = ProcessItem;
		if (processItem2 != null)
		{
			processItem2.SetUIActive(true);
		}
	}

	private void SetCompleteQuestName()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData && (int)behaviorTreeViewShowData.BtType == 1)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(behaviorTreeViewShowData.TreeConfigId);
			GetText(6).SetText(quest?.Name ?? string.Empty, true);
		}
	}

	private void SetNiagaraColor(float _)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (ShowData == null)
		{
			return;
		}
		Nullable questMarkConfig = QuestNewConfig.Instance.GetQuestMarkConfig(ShowData.TrackIconConfigId);
		if (questMarkConfig.HasValue)
		{
			UUINiagara uiNiagara = GetUiNiagara(7);
			if (uiNiagara != null)
			{
				TaskMark value = questMarkConfig.Value;
				((UUIItem)uiNiagara).SetColor(FColor.FromHex(value.TrackTextStartEffectColor));
				uiNiagara.ActivateSystem(true);
			}
		}
	}

	private void OnForceRefresh(long treeIncId)
	{
		if (treeIncId == ShowData?.Id && CurProcessId == 0)
		{
			OnTickImp(0);
		}
	}

	public bool CheckVisible()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!BattleUiModel.Instance.IsMissionPanelVisible)
		{
			return false;
		}
		if (ShowData != null)
		{
			Dictionary<EMissionItemView, bool>? isShowingMissionViewItems = BattleUiModel.Instance.IsShowingMissionViewItems;
			if (isShowingMissionViewItems != null && isShowingMissionViewItems.GetValueOrDefault(ViewType))
			{
				if (ShowData is BehaviorTreeViewShowData behaviorTreeViewShowData)
				{
					if ((int)behaviorTreeViewShowData.BtType == 1 && GameModeController.Instance.IsInInstance())
					{
						return false;
					}
					LogicTreeContainer logicTreeContainer = GeneralLogicTreeUtil.Instance.GetLogicTreeContainer(behaviorTreeViewShowData.BtType, behaviorTreeViewShowData.TreeConfigId);
					if (logicTreeContainer == null || !logicTreeContainer.CanShowTrackExpression())
					{
						return false;
					}
				}
				return !MissionViewStepTextUtil.CheckShowConfigEmpty(ShowData);
			}
		}
		return false;
	}
}
