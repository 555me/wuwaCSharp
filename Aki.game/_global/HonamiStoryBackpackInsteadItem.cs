using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryBackpackInsteadItem : UiPanelBase
{
	private enum EReplace
	{
		BtnCancel,
		SpriteBg,
		Icon,
		TxtTips
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedCancel));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text, "HonamiStory_ChooseSlot");
	}

	public void SetVisible(bool isVisible)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SetUiActive(isVisible);
		if (isVisible)
		{
			HonamiStoryItemDataBase insteadItem = HonamiStoryModel.Instance.GetBackpackLogic().GetInsteadItem();
			Nullable qualityConfig = insteadItem.GetQualityConfig();
			HonamiStoryItemQuality value = qualityConfig.Value;
			SetSpriteByPath(value.GridBg, GetSprite(1), setSize: false);
			SetTextureByPath(insteadItem.GetIconTexture(), GetTexture(2));
		}
	}

	private void OnClickedCancel()
	{
		HonamiStoryModel.Instance.GetBackpackLogic()?.SetLogicState(EHonamiStoryBackpackLogicState.Normal);
	}
}
