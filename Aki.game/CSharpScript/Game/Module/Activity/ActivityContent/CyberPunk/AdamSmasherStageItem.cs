using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherStageItem : GridProxyAbstract<IAdamSmasherStageItemData>
{
	private enum EStageItemComponent
	{
		ToggleBtn,
		IndexText,
		NameText,
		LockPanel,
		NormalPanel,
		SelectItem,
		FinishItem,
		RedDot,
		BossPanel,
		BossLockPanel,
		DecorationSprite,
		FinishSprite
	}

	private const string NormalColor = "#666666FF";

	private const string HardColor = "#ff606f";

	public Action<int>? OnStageClick;

	private IAdamSmasherStageItemData? StageData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(0, typeof(UUIExtendToggle)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	public int GetStageId()
	{
		return StageData?.StageId ?? 0;
	}

	public override void Refresh(IAdamSmasherStageItemData data, bool isSelected, int gridIndex)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		StageData = data;
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.IsHard ? "" : data.IndexText, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		((UUIItem)GetText(1)).useChangeColor = data.IsUnlocked && !data.IsHard;
		((UUIItem)GetText(2)).useChangeColor = data.IsUnlocked && !data.IsHard;
		((UUIItem)GetText(2)).SetColor(data.IsHard ? FColor.FromHex("#ff606f") : FColor.FromHex("#666666FF"));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnlocked && !data.IsHard);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsUnlocked && !data.IsHard);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(AdamSmasherController.Instance.IsStageCleared(data.StageId));
		}
		UUIItem? item4 = GetItem(8);
		if (item4 != null)
		{
			item4.SetUIActive(data.IsHard);
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(data.IsHard && !data.IsUnlocked);
		}
		RefreshDecorationSprite(data);
	}

	public void RefreshDecorationSprite(IAdamSmasherStageItemData data)
	{
		string path = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity34/Cyberpunk/Challenge" + (data.IsHard ? "/SP_TogLevelSelDecoSP.SP_TogLevelSelDecoSP" : "/SP_TogLevelSelDecoNor.SP_TogLevelSelDecoNor");
		SetSpriteByPath(path, GetSprite(10), setSize: false);
		string path2 = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity34/Cyberpunk/Challenge" + (data.IsHard ? "/SP_IconTogFinishSP.SP_IconTogFinishSP" : "/SP_IconTogFinishNor.SP_IconTogFinishNor");
		SetSpriteByPath(path2, GetSprite(11), setSize: false);
	}

	public void SetToggleActive(bool selected)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (StageData != null)
		{
			EToggleState val = (EToggleState)(selected ? 1 : 0);
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(val, false, false, false);
			}
			bool useChangeColor = (selected || StageData.IsUnlocked) && !StageData.IsHard;
			((UUIItem)GetText(1)).useChangeColor = useChangeColor;
			((UUIItem)GetText(2)).useChangeColor = useChangeColor;
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		if (StageData != null)
		{
			(UiManager.Instance.GetViewByName(EUiViewName.AdamSmasherSelectView) as AdamSmasherSelectView)?.ChangeStageId(StageData.StageId);
		}
	}
}
