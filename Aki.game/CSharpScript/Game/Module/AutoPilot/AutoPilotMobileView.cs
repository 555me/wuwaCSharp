using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotMobileView : AutoPilotView
{
	private enum EAutoPilotMobileComponents
	{
		SkipBtn,
		ExitBtn,
		MovieBtn,
		MovieBtnProgress,
		PhotoBtn,
		MovieBtnIcon,
		RideShareBtn,
		RightDownBtnRoot,
		RideShareProgress
	}

	private UUITexture? RideShareProgress;

	private bool IsSkipConfirmBoxShow = true;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISpriteTransition));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override int GetSkipBtnCompId()
	{
		return 0;
	}

	protected override int GetRideShareBtnCompId()
	{
		return 6;
	}

	protected override int GetExitBtnCompId()
	{
		return 1;
	}

	protected override int GetPhotoBtnCompId()
	{
		return 4;
	}

	protected override int GetMovieBtnCompId()
	{
		return 2;
	}

	protected override int GetMovieBtnProgressCompId()
	{
		return 3;
	}

	protected override void InitUi()
	{
		base.InitUi();
		InitRideShareProgress();
	}

	protected override void HandleClickSkipBtn()
	{
		if (AutoPilotModel.Instance.IsSkipConfirmBoxShow)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SkipPlot);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
			confirmBoxDataNew.SetToggleFunction(OnToggle);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				AutoPilotModel.Instance.IsSkipConfirmBoxShow = IsSkipConfirmBoxShow;
				AutoPilotController.Instance.SkipToTarget();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			AutoPilotController.Instance.SkipToTarget();
		}
	}

	private void OnToggle(bool isSelectOn)
	{
		IsSkipConfirmBoxShow = !isSelectOn;
	}

	private void InitRideShareProgress()
	{
		RideShareProgress = GetTexture(8);
	}

	protected override void UpdateRideShareProgress(float progress)
	{
		UUITexture? rideShareProgress = RideShareProgress;
		if (rideShareProgress != null)
		{
			rideShareProgress.SetFillAmount(progress);
		}
	}
}
