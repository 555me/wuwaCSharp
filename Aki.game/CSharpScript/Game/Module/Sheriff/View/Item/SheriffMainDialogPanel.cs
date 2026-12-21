using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainDialogPanel : UiPanelBase
{
	private static class EDefine
	{
		public const int TexRole = 0;

		public const int BtnNextPage = 1;

		public const int PanelTitle = 2;

		public const int TxtTitle = 3;

		public const int TxtList = 4;

		public const int PanelButton = 5;

		public const int BtnLeft = 6;

		public const int BtnRight = 7;

		public const int SpriteArrow = 8;
	}

	protected List<string> TalkList = new List<string>();

	protected int CurTalkIndex;

	protected LevelSequencePlayer LevelSequencePlayer;

	protected TsUiBlur UiBlur;

	public SheriffMainDialogPanel(TsUiBlur uiBlur)
	{
		UiBlur = uiBlur;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnNextPage));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnCloseSeqEnd);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(7);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		string text;
		switch (PlayerInfoModel.Instance.GetPlayerGender())
		{
		case EPlayerGender.None:
			return;
		default:
			text = "T_SkyEyeRoleFemale";
			break;
		case EPlayerGender.Male:
			text = "T_SkyEyeRoleMale";
			break;
		}
		string resourceId = text;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(0));
	}

	public void Refresh(List<string> stateIds)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		if (stateIds.Count == 0)
		{
			SetUiBlurEnabled(enabled: false);
			return;
		}
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		SetUiBlurEnabled(enabled: true);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		TalkList.Clear();
		CurTalkIndex = 0;
		foreach (ActionInfo flowStateAction in FlowConfig.Instance.GetFlowStateActions(stateIds[0], int.Parse(stateIds[1]), int.Parse(stateIds[2])))
		{
			if ((int)flowStateAction.Name != 87)
			{
				continue;
			}
			ActionParams val = flowStateAction.Params;
			foreach (ITalkItem talkItem in ((ShowTalk)((val is ShowTalk) ? val : null)).TalkItems)
			{
				TalkList.Add(talkItem.TidTalk ?? "");
			}
		}
		ShowTalk();
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		UiBlur.EnableUiBlur = enabled;
		UiBlurLogic.Instance.RefreshUiBlur();
	}

	private void ShowTalk()
	{
		if (CurTalkIndex >= TalkList.Count)
		{
			if (LevelSequencePlayer.IsPlayingSequence("Start"))
			{
				LevelSequencePlayer.StopSequenceByKey("Start");
			}
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			SetUiBlurEnabled(enabled: false);
		}
		else
		{
			string text = TalkList[CurTalkIndex];
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
	}

	private void OnClickBtnNextPage()
	{
		CurTalkIndex++;
		ShowTalk();
	}

	private void OnCloseSeqEnd(string seqName)
	{
		if (seqName == "Close")
		{
			SetUiActive(visibility: false);
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "SheriffMainViewDialogClose");
		}
	}
}
