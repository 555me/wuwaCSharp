using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection.SelectServer;

public class HotFixNetworkDetectSelectItem : LaunchComponentsAction, IHotFixLayoutItem
{
	private static class EComponents
	{
		public const int StripToggle = 0;

		public const int TxtServerName = 1;

		public const int ServerInfo = 2;

		public const int RoleNode = 3;

		public const int TxtLevel = 4;

		public const int PnlState = 5;
	}

	public IHotFixNetworkDetectSelectData? Data;

	public Action? OnToggleStateChange;

	public void SetRootActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnSelectServerToggleEvent);
	}

	public UUIExtendToggle GetToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnBeforeDestroy()
	{
		((FMulticastScriptDelegate)GetExtendToggle(0).OnStateChange).Clear();
	}

	public void RefreshToggleState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData == Data.LoginServersData;
		GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
	}

	protected override void OnShow()
	{
		UpdateServerInfo();
		RefreshToggleState();
	}

	public void Refresh(IHotFixLayoutData data)
	{
		Data = (IHotFixNetworkDetectSelectData)data;
	}

	private void UpdateServerInfo()
	{
		GetText(1).SetText(Data.LoginServersData.name, true);
	}

	private void OnSelectServerToggleEvent(EToggleState state)
	{
		if (Data != null)
		{
			HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData = Data.LoginServersData;
		}
		OnToggleStateChange?.Invoke();
	}
}
