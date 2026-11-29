using System;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixDownLoadTabItem : LaunchComponentsAction, IHotFixLayoutItem
{
	private static class EHotFixDownLoadTabData
	{
		public const int Toggle = 0;

		public const int NameText = 1;

		public const int SpaceText = 2;
	}

	private int TabIndex;

	public Action<int, UUIExtendToggle>? OnClickExtendToggleCallBack;

	private UUIExtendToggle? ToggleRef;

	public void SetRootActor(AActor actor)
	{
		SetRootActorLaunchComponentsAction(actor);
	}

	protected override void OnStart()
	{
		ToggleRef = GetExtendToggle(0);
		ToggleRef.OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1 && OnClickExtendToggleCallBack != null)
			{
				OnClickExtendToggleCallBack(TabIndex, ToggleRef);
			}
		}));
	}

	public void Refresh(IHotFixLayoutData data)
	{
		IHotFixDownLoadTabItemData hotFixDownLoadTabItemData = (IHotFixDownLoadTabItemData)data;
		TabIndex = hotFixDownLoadTabItemData.TabId;
		LauncherDownLoadConfig downLoadTabConfig = LauncherConfigLib.Instance.GetDownLoadTabConfig(TabIndex.ToString());
		HotFixManager.SetLocalText(GetText(1), downLoadTabConfig?.Title);
		long resSize = ResourceDiffUpdaterManager.Instance.GetResSize((EResUpdateType)TabIndex, GetSelectTier());
		GetText(2).SetText(HotFixManager.ByteConverter(resSize), true);
		LauncherLog.Instance.Info("HotFixDownLoadTabItem", ("byte", (object)resSize));
	}

	public void Select()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}

	public void RefreshSpace()
	{
		long resSize = ResourceDiffUpdaterManager.Instance.GetResSize((EResUpdateType)TabIndex, GetSelectTier());
		GetText(2).SetText(HotFixManager.ByteConverter(resSize), true);
		LauncherLog.Instance.Info("HotFixDownLoadTabItem-RefreshSpace", ("byte", (object)resSize));
	}

	private static ETier? GetSelectTier()
	{
		if (HotFixManager.SelectResourceQualityTier == ETier.None)
		{
			return null;
		}
		return HotFixManager.SelectResourceQualityTier;
	}
}
