using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GetLinkBtn : UiPanelBase
{
	private enum EBtnGetLinkComponent
	{
		BtnLink,
		SpriteTrackIcon,
		TxtLink
	}

	private int CurGetWayId;

	private Action? OnClickGetLink;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClicked)) };
	}

	public void RefreshByGetWayId(int getWayId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		CurGetWayId = getWayId;
		Nullable configById = GetWayConfig.Instance.GetConfigById(getWayId);
		if (configById.HasValue)
		{
			AccessPath value = configById.Value;
			switch (value.Type)
			{
			case 2:
				((UUISelectableComponent)GetButton(0)).SetSelfInteractive(true);
				((UUIItem)GetSprite(1)).SetUIActive(true);
				break;
			case 1:
				((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
				((UUIItem)GetSprite(1)).SetUIActive(false);
				break;
			}
			value = configById.Value;
			SetLinkText(value.Description);
			OnClickGetLink = () =>
			{
				SkipTaskManager.RunByConfigId(getWayId);
			};
		}
	}

	public void SetLinkText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textId);
	}

	private void OnButtonClicked()
	{
		OnClickGetLink?.Invoke();
	}
}
