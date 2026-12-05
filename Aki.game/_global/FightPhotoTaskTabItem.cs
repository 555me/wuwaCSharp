using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoTaskTabItem : GridProxyAbstract<PhotoFightRewardTab>
{
	private enum EComponents
	{
		ToggleRoot,
		TextTabName,
		ItemRedDot
	}

	private Nullable Data;

	public FightPhotoActivityData activityData;

	public Action<int> OnToggleClickCallBack = (int tabId) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	public override void Refresh(PhotoFightRewardTab data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabTitle);
		bool uIActive = activityData.IsTaskHasRedDotByTab(data.TabId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Action<int> onToggleClickCallBack = OnToggleClickCallBack;
		PhotoFightRewardTab value = Data.Value;
		onToggleClickCallBack(value.TabId);
	}

	public override object GetKey(PhotoFightRewardTab data, int displayIndex)
	{
		return data.TabId;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
