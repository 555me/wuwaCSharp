using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.VehicleSystem;
using UnrealEngine;

namespace Aki.Game.Module.BlackScreen;

public sealed class BlackScreenVehicleSwitchLoadingView : BlackScreenViewBase
{
	private static class EComponents
	{
		public const int TexVehicleIconLoading = 0;

		public const int TxtNameLoading = 1;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private string ShowAnimType = "None";

	private string HideAnimType = "None";

	private readonly BlackScreenViewData ViewData = new BlackScreenViewData();

	private UUITexture TexVehicleIconLoading => GetTexture(0);

	private UUIText TxtNameLoading => GetText(1);

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceCloseEvent);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.ShowWithOutAnim, ShowWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Show, ShowDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.HideWithOutAnim, HideWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Hide, HideDelegate);
		LguiUtil.Instance.SetActorIsPermanent((AActor?)(object)RootActor, isPermanent: true, hasChild: true);
		ViewData.TriggerCurrentStateDelegate();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		ResetPromiseData();
	}

	public override void ShowTemp(string showAnimType, string colorType)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		CreateShowPromise();
		int switchToFunctionId = VehicleSystemController.Instance.SwitchToFunctionId;
		Nullable vehicleEntryConfig = VehicleSystemModel.Instance.GetVehicleEntryConfig(switchToFunctionId);
		if (!vehicleEntryConfig.HasValue)
		{
			return;
		}
		VehicleEntry valueOrDefault = vehicleEntryConfig.GetValueOrDefault();
		LguiUtil instance = LguiUtil.Instance;
		UUIText txtNameLoading = TxtNameLoading;
		FunctionCondition value = FunctionConfig.Instance.GetFunctionCondition(switchToFunctionId).Value;
		instance.SetLocalTextNew(txtNameLoading, value.Title);
		SetTextureByPath(valueOrDefault.IconTexturePath, TexVehicleIconLoading, null, (bool _) =>
		{
			string showAnimType2 = ShowAnimType;
			ShowAnimType = showAnimType;
			bool flag = showAnimType != "None";
			if (!ViewData.SwitchState((!flag) ? BlackScreenViewData.EState.ShowWithOutAnim : BlackScreenViewData.EState.Show))
			{
				ShowAnimType = showAnimType2;
			}
		});
	}

	public override void HideTemp(string hideAnimType)
	{
		CreateHidePromise();
		string hideAnimType2 = HideAnimType;
		HideAnimType = hideAnimType;
		bool flag = hideAnimType != "None";
		if (!ViewData.SwitchState(flag ? BlackScreenViewData.EState.Hide : BlackScreenViewData.EState.HideWithOutAnim))
		{
			HideAnimType = hideAnimType2;
		}
	}

	private void OnSequenceCloseEvent(string sequenceName)
	{
		if (sequenceName == ShowAnimType)
		{
			FinishShowPromise();
		}
		else if (sequenceName == HideAnimType)
		{
			FinishHidePromise();
			SetUiActive(visibility: false);
		}
	}

	private void ShowWithOutAnimDelegate()
	{
		SetUiActive(visibility: true);
		FinishShowPromise();
	}

	private void ShowDelegate()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName(ShowAnimType);
	}

	private void HideWithOutAnimDelegate()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
		SetUiActive(visibility: false);
		FinishHidePromise();
	}

	private void HideDelegate()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName(HideAnimType);
	}
}
