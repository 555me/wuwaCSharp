using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Role.Item;

public class RoleSkinObtainItem : GridProxyAbstract<IGetWayItemData>
{
	private enum EComponentDefine
	{
		Button,
		UnlockItem,
		LockItem,
		Name,
		LockName
	}

	private IGetWayItemData Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	private void OnClick()
	{
		if (Data.Type == EGetWayItemType.CanJump)
		{
			SkipTaskManager.RunByConfigId(Data.Id, Data.Id);
		}
	}

	public override void Refresh(IGetWayItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool flag = Data.Type == EGetWayItemType.CanJump;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.Text);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), Data.Text);
	}
}
