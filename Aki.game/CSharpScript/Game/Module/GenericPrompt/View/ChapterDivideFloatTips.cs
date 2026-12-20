using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class ChapterDivideFloatTips : GenericPromptFloatTipsBase
{
	private class EChapterDivideFloatTips
	{
		public const int PredictionText = 2;

		public const int ChapterIcon = 3;

		public const int BtnMask = 4;
	}

	private Nullable CurrentChapterConf;

	public ChapterDivideFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIText)));
		ComponentRegisterInfos.Add((3, typeof(UUITexture)));
		ComponentRegisterInfos.Add((4, typeof(UUIButtonComponent)));
		BtnBindInfo.Add((4, new Action(OnClickBtnMask)));
	}

	private void ResetChildrenAlpha()
	{
		RootItem.SetAlpha(1f);
		((UUIItem)MainText).GetParentAsUIItem().GetParentAsUIItem().SetAlpha(1f);
	}

	protected override void OnAfterShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ResetChildrenAlpha();
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetRaycastTarget(true);
			}
		}
	}

	private void FetchCurrentChapterConf(int chapterId)
	{
		CurrentChapterConf = ConfigQuestChapterById.GetConfig(chapterId, true);
		if (!CurrentChapterConf.HasValue)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)10, "策划的章节Id配错了！！", new ReadOnlySpan<(string, object)>(("错误的章节Id", (object)chapterId)));
		}
	}

	protected override void SetExtraText(params IReadOnlyList<object?> param)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (param.Count > 0 && int.TryParse(param[0].ToString(), out var result))
		{
			FetchCurrentChapterConf(result);
		}
		if (CurrentChapterConf.HasValue)
		{
			QuestChapter value = CurrentChapterConf.Value;
			SetTextureByPath(value.ChapterIcon, GetTexture(3));
		}
		if (CurrentChapterConf.HasValue)
		{
			ExtraText.SetText(CombineChapterExtraText(CurrentChapterConf.Value), true);
		}
		if (param.Count > 1 && param[1] is string text)
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetRaycastTarget(false);
			}
		}
		if (ViewInfo.Name == EUiViewName.ChapterEndFloatTips || ViewInfo.Name == EUiViewName.FlowChapterEndTips)
		{
			if (OpenParam is UiViewData uiViewData)
			{
				uiViewData.StartSequenceName = "Accomplish";
				UiViewSequence?.SetSequenceName(uiViewData);
			}
		}
		else if ((ViewInfo.Name == EUiViewName.ChapterA || ViewInfo.Name == EUiViewName.PlotChapterA) && OpenParam is UiParam { ChapterState: var chapterState } && (int)chapterState.GetValueOrDefault() == 1)
		{
			UiViewData uiViewData2 = (UiViewData)OpenParam;
			uiViewData2.StartSequenceName = "Accomplish";
			UiViewSequence?.SetSequenceName(uiViewData2);
		}
	}

	public string CombineChapterExtraText(QuestChapter chapterConf)
	{
		string obj = ConfigMultiTextLang.GetLocalTextNew(chapterConf.ChapterNum, (string)null) ?? string.Empty;
		string text = ConfigMultiTextLang.GetLocalTextNew(chapterConf.SectionNum, (string)null) ?? string.Empty;
		return obj + "·" + text;
	}

	private void OnClickBtnMask()
	{
		CloseMe((bool success) =>
		{
			if (success)
			{
				Data.CloseCallback?.Invoke();
			}
		});
	}
}
