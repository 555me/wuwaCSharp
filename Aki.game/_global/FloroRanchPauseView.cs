using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchPauseView : UiViewBase
{
	private class EComponent
	{
		public const int ExitButton = 0;

		public const int ReStartButton = 1;

		public const int ContinueButton = 2;

		public const int SaveAndExitButton = 3;
	}

	public FloroRanchPauseView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickExitButton));
		num++;
		span2[num] = (1, new Action(OnClickReStartButton));
		num++;
		span2[num] = (2, new Action(OnClickContinueButton));
		num++;
		span2[num] = (3, new Action(OnClickSaveAndExitButton));
		BtnBindInfo = list2;
	}

	private void OnClickExitButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchExitConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (FloroRanchGamePlayModel.Instance.IsEndlessMode)
			{
				FloroRanchGamePlayModel.Instance.ChangeState(EFloroRanchStageStateType.StageSuccess);
			}
			else
			{
				FloroRanchGamePlayModel.Instance.ChangeState(EFloroRanchStageStateType.StageFail);
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickReStartButton()
	{
		FloroRanchGamePlayModel.Instance.ReStartGame();
	}

	private void OnClickContinueButton()
	{
		CloseMe((bool _) =>
		{
			FloroRanchGamePlayModel.Instance.ResumeGame();
		});
	}

	private void OnClickSaveAndExitButton()
	{
		FloroRanchController.Instance.SendFloroRanchOutRequest(FloroRanchGamePlayModel.Instance.ActivityId, FloroRanchGamePlayModel.Instance.SubInstanceId);
		FloroRanchGamePlayModel.Instance.ExitGame(needSettle: false);
	}
}
