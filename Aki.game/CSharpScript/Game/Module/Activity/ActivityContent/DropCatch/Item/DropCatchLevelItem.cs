using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchLevelItem : GridProxyAbstract<IDropCatchLevelItemData>
{
	private int CfgId;

	private Action<int, int> ClickCallback = (int configId, int index) =>
	{
	};

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIExtendToggle)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnClicked)) };
	}

	public void SetClickCallback(Action<int, int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(IDropCatchLevelItemData data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			CfgId = data.CfgId;
			SetToggleSelect(isSelected);
			string text = (gridIndex + 1).ToString();
			int romaIndex = GetRomaIndex(data.State.GetValueOrDefault());
			SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/Num/Roman/RomanB/SP_RomanA0{0}.SP_RomanA0{1}", new string[2] { text, text }), GetSprite(romaIndex), setSize: false);
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(data.State == EDropCatchLevelState.Lock);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(data.State == EDropCatchLevelState.Unlock);
			}
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(data.State == EDropCatchLevelState.Rewarded);
			}
			UUIItem? item4 = GetItem(7);
			if (item4 != null)
			{
				item4.SetUIActive(data.HasRedPoint);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleSelect(select: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(select: false);
	}

	private void OnClicked(EToggleState state)
	{
		ClickCallback?.Invoke(CfgId, GridIndex);
	}

	public void SetToggleSelect(bool select)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(select ? 1 : 0), false, false, false);
		}
	}

	private int GetRomaIndex(EDropCatchLevelState state)
	{
		return state switch
		{
			EDropCatchLevelState.Unlock => 1, 
			EDropCatchLevelState.Rewarded => 5, 
			_ => 3, 
		};
	}
}
