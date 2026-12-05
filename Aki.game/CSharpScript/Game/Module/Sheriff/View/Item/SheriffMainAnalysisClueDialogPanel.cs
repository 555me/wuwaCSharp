using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainAnalysisClueDialogPanel : UiPanelBase
{
	private static class EDialogDefine
	{
		public const int TexRole = 0;

		public const int BtnNextPage = 1;

		public const int PanelTitle = 2;

		public const int TxtTitle = 3;

		public const int TxtList = 4;

		public const int PanelBtn = 5;

		public const int BtnLeft = 6;

		public const int BtnRight = 7;

		public const int SpriteArrow = 8;
	}

	protected SheriffMainProxy Proxy;

	public Action? RefreshDialogCallback;

	protected ButtonItem? NextBtn;

	protected ISheriffQuestionResultJsonConfig? QuestionConfig;

	protected LevelSequencePlayer LevelSequencePlayer;

	public SheriffMainAnalysisClueDialogPanel(SheriffMainProxy proxy)
	{
		Proxy = proxy;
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
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (1, new Action(OnClickBtnNextPage));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		NextBtn = new ButtonItem(GetItem(7));
		NextBtn.SetFunction(OnClickBtnRight);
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

	public void RefreshTitleText(string text)
	{
		GetText(3).ShowTextNew(text);
	}

	public void RefreshDialogText(string text)
	{
		GetText(4).ShowTextNew(text);
	}

	public void RefreshDialogPanel(EClueState state)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(8)).SetUIActive(state == EClueState.Success);
		GetItem(2).SetUIActive(state != EClueState.Success);
		GetItem(5).SetUIActive(state != EClueState.Success);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == EClueState.Success);
		}
		NextBtn?.SetUiActive(state == EClueState.Conclusion);
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(state == EClueState.Fail);
		}
		if (state == EClueState.Conclusion)
		{
			UiManager.Instance.OpenView(EUiViewName.SheriffAnalysisResultPop, true);
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Start");
		}
	}

	public void RefreshNextBtnText(bool isEnding)
	{
		string textId = (isEnding ? "Inference_Desc_21" : "Inference_Desc_12");
		NextBtn.SetLocalTextNew(textId);
	}

	public void SetNextQuestionIdOrEnding(ISheriffQuestionResultJsonConfig config)
	{
		QuestionConfig = config;
	}

	private void OnClickBtnLeft()
	{
		Proxy.DoAfterAnalysisClueLogic(isReset: true);
	}

	private void OnClickBtnRight(int data)
	{
		Proxy.DoAfterAnalysisClueLogic(isReset: false, QuestionConfig);
	}

	private void OnClickBtnNextPage()
	{
		RefreshDialogCallback?.Invoke();
	}
}
