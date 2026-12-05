using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEventCheckGameplay : SolarSchoolGameplayBase, ISolarSchoolEventCheckViewHandler
{
	private static class GameplayState
	{
		public const string Popup = "Popup";

		public const string OpenView = "OpenView";

		public const string WaitChoice = "WaitChoice";

		public const string Judge = "Judge";

		public const string FakeAnim = "FakeAnim";

		public const string ShowResult = "ShowResult";
	}

	private SolarSchoolEventCheckView? View;

	public Nullable EventCheck;

	private bool JudgeSuccess;

	private int ChosenOptionId;

	private double Rate;

	private int LowRateThreshold;

	private const float RadarExtraRatio = 0.15f;

	private float RadarDisplayMax;

	private float[] PlayerDisplayRadii = Array.Empty<float>();

	private float[] EventDisplayRadii = Array.Empty<float>();

	protected override void OnGameplayStart()
	{
		EventCheck = SolarSchoolConfig.Instance.GetEventCheck(GameplayId);
		if (!EventCheck.HasValue)
		{
			MarkFailed();
			return;
		}
		RadarDisplayMax = CalcRadarDisplayMax();
		PlayerDisplayRadii = BuildPlayerDisplayRadii();
		AddState("Popup", EnterPopup);
		AddState("OpenView", EnterOpenView);
		AddState("WaitChoice", EnterWaitChoice);
		AddState("Judge", EnterJudge);
		AddState("FakeAnim", EnterFakeAnim);
		AddState("ShowResult", EnterShowResult);
	}

	protected override void OnGameplayEnd()
	{
		CloseView();
	}

	private void EnterPopup()
	{
		SolarSchoolEventPopupParam param = new SolarSchoolEventPopupParam
		{
			PopupId = ESolarSchoolPopupId.EventCheckStart,
			OnCloseCallback = () =>
			{
				GotoState("OpenView");
			}
		};
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEventPopupView, param);
	}

	private void EnterOpenView()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEventCheckView, this);
	}

	private void EnterWaitChoice()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		SolarSchoolEventCheck value = EventCheck.Value;
		IReadOnlyList<SolarSchoolEventCheckOpt> opts = instance.GetEventCheckOptListByGroupId(value.OptionGroupId) ?? Array.Empty<SolarSchoolEventCheckOpt>();
		View?.ShowEvent(EventCheck.Value, opts, PlayerDisplayRadii);
	}

	private float CalcRadarDisplayMax()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < attrsShowList.Length; i++)
		{
			num = Math.Max(num, playerData.GetAttr(attrsShowList[i]));
			Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(activityId, (int)attrsShowList[i]);
			int val2 = num2;
			int val3;
			if (!val.HasValue)
			{
				val3 = 0;
			}
			else
			{
				SolarSchoolAttr valueOrDefault = val.GetValueOrDefault();
				val3 = valueOrDefault.MaxValue;
			}
			num2 = Math.Max(val2, val3);
		}
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		SolarSchoolEventCheck value = EventCheck.Value;
		IReadOnlyList<SolarSchoolEventCheckOpt> eventCheckOptListByGroupId = instance.GetEventCheckOptListByGroupId(value.OptionGroupId);
		if (eventCheckOptListByGroupId != null)
		{
			foreach (SolarSchoolEventCheckOpt item in eventCheckOptListByGroupId)
			{
				SolarSchoolEventCheckOpt current = item;
				for (int j = 0; j < attrsShowList.Length && j < current.AttrRequireLength; j++)
				{
					num = Math.Max(num, current.AttrRequire(j));
				}
			}
		}
		float num3 = (float)num * 1.15f;
		if (num2 <= 0)
		{
			return num3;
		}
		return Math.Min(num3, num2);
	}

	private float[] BuildPlayerDisplayRadii()
	{
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		float[] array = new float[attrsShowList.Length];
		for (int i = 0; i < attrsShowList.Length; i++)
		{
			array[i] = ((RadarDisplayMax > 0f) ? Math.Clamp((float)playerData.GetAttr(attrsShowList[i]) / RadarDisplayMax, 0f, 1f) : 0f);
		}
		return array;
	}

	private void EnterJudge()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Nullable eventCheckOpt = SolarSchoolConfig.Instance.GetEventCheckOpt(ChosenOptionId);
		if (!eventCheckOpt.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", GameplayId);
			buffer[1] = ("optionId", ChosenOptionId);
			instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][EventCheck] 选项表缺行，按失败结算", (ReadOnlySpan<(string, object)>)buffer);
			JudgeSuccess = false;
			LowRateThreshold = 0;
			GotoState("FakeAnim");
			return;
		}
		SolarSchoolEventCheckOpt value = eventCheckOpt.Value;
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		int num = attrsShowList.Length;
		double[] array = new double[num];
		double[] array2 = new double[num];
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		EventDisplayRadii = new float[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ((i < value.AttrRequireLength) ? value.AttrRequire(i) : 0);
			array2[i] = playerData.GetAttr(attrsShowList[i]);
			EventDisplayRadii[i] = ((RadarDisplayMax > 0f) ? Math.Clamp((float)(array[i] / (double)RadarDisplayMax), 0f, 1f) : 0f);
		}
		int num2 = (int)Math.Round(SolarSchoolRadarOverlapUtil.CalcProbability(array2, array) * (double)RandomSystem.RAND_PERCENT);
		Rate = num2;
		LowRateThreshold = value.LowSuccessRate;
		int num3 = num2;
		if (SolarSchoolConfig.Instance.TryMapEventProbability(num2, out var mappedPercent))
		{
			num3 = mappedPercent;
		}
		JudgeSuccess = RandomSystem.GetRandomPercent() < (float)num3;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("configId", GameplayId);
		buffer2[1] = ("optionId", ChosenOptionId);
		buffer2[2] = ("realPercent", num2);
		buffer2[3] = ("finalPercent", num3);
		buffer2[4] = ("success", JudgeSuccess);
		instance2.Info((ELogModule)352, (ELogAuthor)38, "[SolarSchool][EventCheck] 概率判定", (ReadOnlySpan<(string, object)>)buffer2);
		GotoState("FakeAnim");
	}

	private void EnterFakeAnim()
	{
		View?.PlayJudgeAnim(JudgeSuccess, Rate, LowRateThreshold, EventDisplayRadii);
	}

	private void EnterShowResult()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolEventCheckOpt value = SolarSchoolConfig.Instance.GetEventCheckOpt(ChosenOptionId).Value;
		if (value.AddScore != 0 && SolarSchoolGamePlayModel.Instance.InstanceType == ESolarSchoolInstanceType.Exam)
		{
			if (JudgeSuccess)
			{
				SolarSchoolGamePlayModel.Instance.AddCurrentExamScore(value.AddScore);
			}
		}
		else
		{
			int num = (JudgeSuccess ? value.RewardSuccess : value.RewardFail);
			if (num > 0)
			{
				SolarSchoolRewardCenter.Instance.TryGiveReward(num);
			}
		}
		int[] array = (JudgeSuccess ? value.SuccessActionList() : value.FailActionList());
		foreach (int actionId in array)
		{
			PushSerialAction(actionId);
		}
		View?.ShowResult(JudgeSuccess, JudgeSuccess ? value.SuccessDescKey : value.FailDescKey);
	}

	private void PushSerialAction(int actionId)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(actionId);
		if (solarSchoolActionBase != null && !instance.TryInjectActionToCurrentTask(solarSchoolActionBase))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", actionId);
			buffer[1] = ("actionType", solarSchoolActionBase.GetType().Name);
			instance2.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][EventCheck] 结束串行 Action 加入当前 Task 失败", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void OnViewReady(SolarSchoolEventCheckView view)
	{
		View = view;
		GotoState("WaitChoice");
	}

	public void OnChoiceSelected(int optionId)
	{
		ChosenOptionId = optionId;
		GotoState("Judge");
	}

	public void OnJudgeAnimFinished()
	{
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
			CloseOpeningView(EUiViewName.SolarSchoolEventCheckView);
			return;
		}
		SolarSchoolEventCheckView? view = View;
		View = null;
		view.CloseMe();
	}
}
