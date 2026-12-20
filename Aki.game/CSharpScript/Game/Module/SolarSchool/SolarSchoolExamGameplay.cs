using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolExamGameplay : SolarSchoolGameplayBase, ISolarSchoolExamViewHandler
{
	private static class GameplayState
	{
		public const string OpenView = "OpenView";

		public const string WaitChoice = "WaitChoice";

		public const string ShowResult = "ShowResult";
	}

	private SolarSchoolExamView? View;

	private readonly List<int> ChoiceIds = new List<int>();

	private bool JudgeSuccess;

	protected override void OnGameplayStart()
	{
		if (!SolarSchoolConfig.Instance.GetExamEvent(GameplayId).HasValue)
		{
			MarkFailed();
			return;
		}
		AddState("OpenView", EnterOpenView);
		AddState("WaitChoice", EnterWaitChoice);
		AddState("ShowResult", EnterShowResult);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolExamView, this);
	}

	private void EnterWaitChoice()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Nullable examEvent = SolarSchoolConfig.Instance.GetExamEvent(GameplayId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("configId", GameplayId);
		ref(string, object) reference = ref buffer[1];
		SolarSchoolExamEvent value = examEvent.Value;
		reference = ("choiceGroupId", value.ChoiceGroupId);
		instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 等待选择选项", (ReadOnlySpan<(string, object)>)buffer);
		ChoiceIds.Clear();
		SolarSchoolConfig instance2 = SolarSchoolConfig.Instance;
		value = examEvent.Value;
		foreach (SolarSchoolExamChoice item in instance2.GetExamChoiceListByGroupId(value.ChoiceGroupId) ?? Array.Empty<SolarSchoolExamChoice>())
		{
			SolarSchoolExamChoice current = item;
			ChoiceIds.Add(current.Id);
		}
		View?.ShowEvent(examEvent.Value, ChoiceIds);
	}

	private void EnterShowResult()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (JudgeSuccess)
		{
			Nullable examEvent = SolarSchoolConfig.Instance.GetExamEvent(GameplayId);
			SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
			int value;
			if (!examEvent.HasValue)
			{
				value = 0;
			}
			else
			{
				SolarSchoolExamEvent valueOrDefault = examEvent.GetValueOrDefault();
				value = valueOrDefault.AddScore;
			}
			instance.AddCurrentExamScore(value);
		}
		View?.ShowResult(JudgeSuccess);
	}

	public void OnViewReady(SolarSchoolExamView view)
	{
		View = view;
		GotoState("WaitChoice");
	}

	public void OnChoiceSelected(int choiceId)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Nullable examChoice = SolarSchoolConfig.Instance.GetExamChoice(choiceId);
		if (!examChoice.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", GameplayId);
			buffer[1] = ("choiceId", choiceId);
			instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 选项表缺行，按答错结算", (ReadOnlySpan<(string, object)>)buffer);
			JudgeSuccess = false;
		}
		else
		{
			SolarSchoolExamChoice value = examChoice.Value;
			JudgeSuccess = value.IsCorrect;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("configId", GameplayId);
		buffer2[1] = ("choiceId", choiceId);
		buffer2[2] = ("success", JudgeSuccess);
		instance2.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 选项判定", (ReadOnlySpan<(string, object)>)buffer2);
		GotoState("ShowResult");
	}

	public void OnResultConfirmed()
	{
		CloseView();
		FinishGameplay();
	}

	public void OnViewClosed()
	{
		View = null;
	}

	private void CloseView()
	{
		if (View == null)
		{
			CloseOpeningView(EUiViewName.SolarSchoolExamView);
			return;
		}
		SolarSchoolExamView? view = View;
		View = null;
		view.CloseMe();
	}
}
