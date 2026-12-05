using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShareBtnItem : UiPanelBase
{
	private enum EChildType
	{
		ShareBtn,
		ShareTips,
		Icon,
		TxtCost
	}

	private EShareActionId ShareActionId = EShareActionId.Photo;

	private Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickShare)) };
	}

	private void OnClickShare()
	{
		if (ClickCallback != null)
		{
			ClickCallback();
		}
	}

	public void SetClickCallBack(Action callback)
	{
		ClickCallback = callback;
	}

	public void SetShareActionId(EShareActionId shareId)
	{
		ShareActionId = shareId;
		SetShareTips();
	}

	private void SetShareTips()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ChannelModel.Instance.CouldGetShareReward(ShareActionId);
		GetItem(1).SetUIActive(flag);
		if (flag)
		{
			Nullable config = ConfigShareRewardById.GetConfig((int)ShareActionId, true);
			UUIText? text = GetText(3);
			ShareReward value = config.Value;
			text.SetText(value.GetReward(1).ToString(), true);
			((UUIItem)GetTexture(2)).SetUIActive(true);
			ItemConfig instance = ItemConfig.Instance;
			value = config.Value;
			ItemInfo value2 = instance.GetConfig(value.GetReward(0).Value).Value;
			string icon = value2.Icon;
			SetTextureByPath(icon, GetTexture(2));
		}
	}
}
