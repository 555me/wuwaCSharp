using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLetterGameplay : SolarSchoolGameplayBase, ISolarSchoolLetterViewHandler
{
	private static class GameplayState
	{
		public const string OpenView = "OpenView";

		public const string ShowPage = "ShowPage";
	}

	private SolarSchoolLetterView? View;

	private readonly List<string> ParagraphIds = new List<string>();

	private int PageEndIndex;

	private int TotalPageCount;

	private int CurrentPageIndex;

	public ELetterAnimType StartAnimType { get; set; } = ELetterAnimType.NewOpen;

	private int PageNumber => CurrentPageIndex + 1;

	protected override void OnGameplayStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable letter = SolarSchoolConfig.Instance.GetLetter(GameplayId);
		if (!letter.HasValue)
		{
			MarkFailed();
			return;
		}
		CalcPageRange(letter.Value);
		if (TotalPageCount <= 0)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Letter] 书信页序为空", new ReadOnlySpan<(string, object)>(("configId", (object)GameplayId)));
			MarkFailed();
			return;
		}
		SolarSchoolLetter value = letter.Value;
		StartAnimType = (ELetterAnimType)value.StartAnimStyle;
		AddState("OpenView", EnterOpenView);
		AddState("ShowPage", EnterShowPage);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolLetterView, this);
	}

	private void EnterShowPage()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable letter = SolarSchoolConfig.Instance.GetLetter(GameplayId);
		if (!letter.HasValue)
		{
			return;
		}
		SolarSchoolLetter value = letter.Value;
		int num = value.PageList(CurrentPageIndex);
		ParagraphIds.Clear();
		Nullable letterPage = SolarSchoolConfig.Instance.GetLetterPage(num);
		if (letterPage.HasValue)
		{
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				SolarSchoolLetterPage value2 = letterPage.Value;
				if (num3 >= value2.ParagraphLength)
				{
					break;
				}
				value2 = letterPage.Value;
				string text = value2.Paragraph(num2);
				if (!string.IsNullOrEmpty(text))
				{
					ParagraphIds.Add(text);
				}
				num2++;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("configId", GameplayId);
		buffer[1] = ("pageId", num);
		buffer[2] = ("pageNumber", PageNumber);
		buffer[3] = ("totalPageCount", TotalPageCount);
		buffer[4] = ("paragraphCount", ParagraphIds.Count);
		instance.Info((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Letter] 展示书信分页", (ReadOnlySpan<(string, object)>)buffer);
		View?.ShowPage(PageNumber, TotalPageCount, IsLastPage(), ParagraphIds);
	}

	public void OnViewReady(SolarSchoolLetterView view)
	{
		View = view;
	}

	public void OnOpeningFinished()
	{
		GotoState("ShowPage");
	}

	public void OnPageTypingFinished()
	{
	}

	public void OnContinueClicked()
	{
		if (CurrentPageIndex >= PageEndIndex)
		{
			CloseView();
			FinishGameplay();
		}
		else
		{
			CurrentPageIndex++;
			GotoState("ShowPage");
		}
	}

	public void OnViewClosed()
	{
		View = null;
	}

	private void CalcPageRange(SolarSchoolLetter letter)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		TotalPageCount = letter.PageListLength;
		PageEndIndex = TotalPageCount - 1;
		if (TotalPageCount > 0)
		{
			int num = IndexOfPage(letter, letter.PageStart, 0);
			int num2 = IndexOfPage(letter, letter.PageEnd, TotalPageCount - 1);
			if (num > num2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("configId", GameplayId);
				buffer[1] = ("pageStart", letter.PageStart);
				buffer[2] = ("pageEnd", letter.PageEnd);
				instance.Warn((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Letter] 起始页在结束页之后，退化为整段 PageList", (ReadOnlySpan<(string, object)>)buffer);
				num = 0;
				num2 = TotalPageCount - 1;
			}
			PageEndIndex = num2;
			CurrentPageIndex = num;
		}
	}

	private int IndexOfPage(SolarSchoolLetter letter, int pageId, int fallbackIndex)
	{
		if (pageId <= 0)
		{
			return fallbackIndex;
		}
		for (int i = 0; i < letter.PageListLength; i++)
		{
			if (letter.PageList(i) == pageId)
			{
				return i;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("configId", GameplayId);
		buffer[1] = ("pageId", pageId);
		instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Letter] 起止页不在 PageList 内，检查配置", (ReadOnlySpan<(string, object)>)buffer);
		return fallbackIndex;
	}

	private bool IsLastPage()
	{
		return PageNumber >= TotalPageCount;
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolLetterView);
			return;
		}
		SolarSchoolLetterView? view = View;
		View = null;
		view.CloseMe();
	}
}
