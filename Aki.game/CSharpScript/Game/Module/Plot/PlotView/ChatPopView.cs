using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class ChatPopView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponents
	{
		public const int ScrollPanel = 0;

		public const int ChatItem = 1;

		public const int Content = 2;
	}

	private const int MAX_CHAT_ITEM_COUNT = 2;

	private const int ON_ALL_TALK_FINISHED_DELAY_MS = 2000;

	private const int VOICE_CALLBACK_TIMEOUT_MS = 10000;

	private const string PROTAGONIST_ICON_FEMALE = "/Game/Aki/UI/UIResources/Common/Image/IconRoleHead256/T_IconRoleHead256_5_a_UI.T_IconRoleHead256_5_a_UI";

	private const string PROTAGONIST_ICON_MALE = "/Game/Aki/UI/UIResources/Common/Image/IconRoleHead256/T_IconRoleHead256_4_a_UI.T_IconRoleHead256_4_a_UI";

	private GenericLayout<ChatItemGrid, ChatItemData>? ChatLayout;

	private readonly List<ChatItemData> AllTalkItems = new List<ChatItemData>();

	private readonly List<ChatItemData> DisplayedItems = new List<ChatItemData>();

	private int CurrentTalkIndex;

	private bool IsPlaying;

	private bool IsWaitingCondition;

	private Action? OnAllShownCallback;

	private int ConditionId;

	private ConditionPassCallback? ConditionCallback;

	private int PlotPlayEventResult;

	private int DialogVersion;

	private TimerHandle? OnAllTalkFinishedTimer;

	private TimerHandle? VoiceCallbackTimeoutTimer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ChatLayout = new GenericLayout<ChatItemGrid, ChatItemData>((UUILayoutBase)(object)GetVerticalLayout(2), CreateChatItem);
		if (OpenParam is ChatPopViewData chatPopViewData)
		{
			if (chatPopViewData.ParentViewId.HasValue)
			{
				UiManager.Instance.GetView(chatPopViewData.ParentViewId.Value)?.AddChild(this);
			}
			if (chatPopViewData.FlowId != null)
			{
				LoadFlowData(chatPopViewData.FlowId);
			}
			OnAllShownCallback = chatPopViewData.OnAllShownCallback;
			ConditionId = chatPopViewData.Condition;
			if (ConditionId > 0)
			{
				RegisterCondition();
			}
			else
			{
				StartPlay();
			}
		}
	}

	private void RegisterCondition()
	{
		IsWaitingCondition = true;
		ConditionCallback = new ConditionPassCallback(OnConditionPass);
		if (!LevelConditionRegistry.Instance.RegisterConditionGroup(ConditionId, ConditionCallback))
		{
			IsWaitingCondition = false;
			ConditionCallback = null;
			StartPlay();
		}
	}

	private void OnConditionPass(object[]? parameters)
	{
		if (IsWaitingCondition)
		{
			UnRegisterCondition();
			StartPlay();
		}
	}

	private void UnRegisterCondition()
	{
		if (IsWaitingCondition)
		{
			IsWaitingCondition = false;
			if (ConditionCallback != null)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(ConditionId, ConditionCallback);
				ConditionCallback = null;
			}
		}
	}

	private void StartPlay()
	{
		if (!IsPlaying)
		{
			IsPlaying = true;
			ShowNextTalk();
		}
	}

	public void LoadFlowData(List<string> flowId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		AllTalkItems.Clear();
		DisplayedItems.Clear();
		CurrentTalkIndex = 0;
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowId[0], int.Parse(flowId[1]), int.Parse(flowId[2]));
		if (flowStateActions == null)
		{
			return;
		}
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name != 87)
			{
				continue;
			}
			foreach (ITalkItem talkItem in ((ShowTalk)item.Params).TalkItems)
			{
				Nullable val = (talkItem.WhoId.HasValue ? ConfigSpeakerById.GetConfig(talkItem.WhoId.Value, true) : ((Nullable)null));
				object obj;
				Speaker val2;
				if (!val.HasValue)
				{
					obj = "";
				}
				else
				{
					PublicUtil instance = PublicUtil.Instance;
					val2 = val.Value;
					obj = instance.GetConfigTextByTable(ETableText.SpeakerName, val2.Id) ?? "";
				}
				string name = (string)obj;
				object obj2;
				if (talkItem.WhoId == 750088)
				{
					obj2 = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male) ? "/Game/Aki/UI/UIResources/Common/Image/IconRoleHead256/T_IconRoleHead256_4_a_UI.T_IconRoleHead256_4_a_UI" : "/Game/Aki/UI/UIResources/Common/Image/IconRoleHead256/T_IconRoleHead256_5_a_UI.T_IconRoleHead256_5_a_UI");
				}
				else
				{
					if (!val.HasValue)
					{
						obj2 = null;
					}
					else
					{
						val2 = val.GetValueOrDefault();
						obj2 = val2.HeadIconAsset;
					}
					if (obj2 == null)
					{
						obj2 = "";
					}
				}
				string icon = (string)obj2;
				string text = PublicUtil.Instance.GetFlowConfigLocalText(talkItem.TidTalk ?? "") ?? "";
				if (!StringUtils.IsEmpty(text))
				{
					AllTalkItems.Add(new ChatItemData
					{
						Icon = icon,
						Name = name,
						Message = text,
						Time = "",
						TidTalk = talkItem.TidTalk
					});
				}
			}
		}
	}

	public bool ShowNextTalk()
	{
		if (CurrentTalkIndex >= AllTalkItems.Count)
		{
			return false;
		}
		foreach (ChatItemData displayedItem in DisplayedItems)
		{
			displayedItem.IsCompleted = true;
		}
		ChatItemData chatItemData = AllTalkItems[CurrentTalkIndex];
		chatItemData.IsCompleted = false;
		DisplayedItems.Add(chatItemData);
		if (DisplayedItems.Count > 2)
		{
			DisplayedItems.RemoveRange(0, DisplayedItems.Count - 2);
		}
		UpdateDisplayedItemModes();
		CurrentTalkIndex++;
		ChatLayout.RefreshByData(DisplayedItems, ScrollToBottom);
		PlayVoiceForItem(chatItemData);
		return true;
	}

	private void UpdateDisplayedItemModes()
	{
		int num = DisplayedItems.Count - 1;
		for (int i = 0; i < DisplayedItems.Count; i++)
		{
			ChatItemData chatItemData = DisplayedItems[i];
			switch (num - i)
			{
			case 0:
				chatItemData.DisplayMode = ChatItemDisplayMode.Start;
				chatItemData.IsCompleted = false;
				break;
			case 1:
				chatItemData.DisplayMode = ChatItemDisplayMode.GreyOnly;
				chatItemData.IsCompleted = true;
				break;
			default:
				chatItemData.DisplayMode = ChatItemDisplayMode.Close;
				chatItemData.IsCompleted = true;
				break;
			}
		}
	}

	private void PlayVoiceForItem(ChatItemData item)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		StopCurrentAudio();
		string tidTalk = item.TidTalk;
		if (tidTalk == null)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "[ChatPopView] 无TidTalk，跳过语音", default(ReadOnlySpan<(string, object)>));
			OnVoiceFinished();
			return;
		}
		Nullable config = ConfigPlotAudioById.GetConfig(tidTalk, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)6, (ELogAuthor)100, "[ChatPopView] 无语音配置，跳过语音", new ReadOnlySpan<(string, object)>(("tidTalk", (object)tidTalk)));
			OnVoiceFinished();
			return;
		}
		int currentVersion = ++DialogVersion;
		string externalSourcesMediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(config.Value);
		PlotPlayEventResult = AudioSystem.Instance.PostEvent("play_vo_caccona_gal", (AActor)null, (Nullable)new PostEventArgs
		{
			ExternalSourceName = "external_caccona_gal_voice",
			ExternalSourceMediaName = externalSourcesMediaName,
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Invalid comparison between Unknown and I4
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)100, "[ChatPopView] [Error_CALLBACK] EAkCallbackType.EndOfEvent", new ReadOnlySpan<(string, object)>(("DialogVersion", (object)DialogVersion)));
				}
				else if ((int)callbackType == 3)
				{
					Log.Instance.Info((ELogModule)115, (ELogAuthor)100, "[ChatPopView] [Error_CALLBACK] EAkCallbackType.Duration", new ReadOnlySpan<(string, object)>(("DialogVersion", (object)DialogVersion)));
				}
				if (currentVersion != DialogVersion)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("DialogVersion", DialogVersion);
					buffer[1] = ("currentVersion", currentVersion);
					instance.Error((ELogModule)115, (ELogAuthor)100, "[ChatPopView] [Error_CALLBACK] DialogVersion Not Matched", (ReadOnlySpan<(string, object)>)buffer);
				}
				else if ((int)callbackType == 0)
				{
					ClearVoiceCallbackTimeoutTimer();
					PlotPlayEventResult = 0;
					OnVoiceFinished();
				}
			}
		});
		StartVoiceCallbackTimeout(currentVersion);
	}

	private void OnVoiceFinished()
	{
		if (IsPlaying && !ShowNextTalk())
		{
			DelayOnAllTalkFinished();
		}
	}

	private void DelayOnAllTalkFinished()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearOnAllTalkFinishedTimer();
		OnAllTalkFinishedTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnAllTalkFinishedTimer = null;
			OnAllTalkFinished();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnAllTalkFinished()
	{
		IsPlaying = false;
		OnAllShownCallback?.Invoke();
		CloseMe();
	}

	public bool HasMoreTalks()
	{
		return CurrentTalkIndex < AllTalkItems.Count;
	}

	public int GetRemainingTalkCount()
	{
		return AllTalkItems.Count - CurrentTalkIndex;
	}

	private void StopCurrentAudio()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DialogVersion++;
		ClearVoiceCallbackTimeoutTimer();
		AudioSystem.Instance.ExecuteAction(PlotPlayEventResult, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = 0
		});
		PlotPlayEventResult = 0;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UnRegisterCondition();
		StopCurrentAudio();
		ClearOnAllTalkFinishedTimer();
		ClearVoiceCallbackTimeoutTimer();
	}

	private void ClearOnAllTalkFinishedTimer()
	{
		if (OnAllTalkFinishedTimer != null)
		{
			TimerSystem.Instance.Remove(OnAllTalkFinishedTimer);
			OnAllTalkFinishedTimer = null;
		}
	}

	private void StartVoiceCallbackTimeout(int currentVersion)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		ClearVoiceCallbackTimeoutTimer();
		VoiceCallbackTimeoutTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			VoiceCallbackTimeoutTimer = null;
			if (currentVersion == DialogVersion)
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)100, "[ChatPopView] [Error_CALLBACK] Voice callback timeout, auto continue", new ReadOnlySpan<(string, object)>(("DialogVersion", (object)DialogVersion)));
				PlotPlayEventResult = 0;
				OnVoiceFinished();
			}
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearVoiceCallbackTimeoutTimer()
	{
		if (VoiceCallbackTimeoutTimer != null)
		{
			TimerSystem.Instance.Remove(VoiceCallbackTimeoutTimer);
			VoiceCallbackTimeoutTimer = null;
		}
	}

	private void ScrollToBottom()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		if (scrollViewWithScrollbar == null)
		{
			return;
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(2);
		UUIItem val = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
		int num = ((val != null) ? val.GetAttachUIChildren() : null)?.Num() ?? 0;
		if (num > 0)
		{
			UUIItem attachUIChild = val.GetAttachUIChild(num - 1);
			if (attachUIChild != null)
			{
				scrollViewWithScrollbar.ScrollToBottomLater(attachUIChild, false);
			}
		}
	}

	private ChatItemGrid CreateChatItem()
	{
		return new ChatItemGrid();
	}
}
