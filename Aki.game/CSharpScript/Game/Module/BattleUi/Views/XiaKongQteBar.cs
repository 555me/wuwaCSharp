using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class XiaKongQteBar : UiPanelBase
{
	private enum EChildType
	{
		BarTexture,
		BarLightTexture
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private XiaKongQteSkillItem? SkillItem;

	private SpecialSkillXiaKong? SpecialSkill;

	private bool IsVisible = true;

	private bool ClickTipVisible;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void Init(XiaKongQteSkillItem skillItem)
	{
		SkillItem = skillItem;
		SkillItem.SetEnable(ClickTipVisible);
	}

	public void Refresh(SpecialSkillXiaKong? specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetTexture(1).SetFillAmount(1f);
		((UUIItem)GetTexture(1)).SetUIActive(false);
		ClickTipVisible = false;
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayer != null)
		{
			LevelSequencePlayer?.Clear();
			LevelSequencePlayer = null;
		}
	}

	public void Tick(float delta)
	{
		if (SpecialSkill == null)
		{
			return;
		}
		if (SpecialSkill.GetNextEndCircleIndex() >= SpecialSkill.GetNextGenCircleIndex())
		{
			SetVisible(visible: false);
			return;
		}
		SetVisible(visible: true);
		float num = SpecialSkill.GetNextEndCircleAttrValue() / SpecialSkill.GetMinAttrValue();
		if (num >= 1f)
		{
			SetClickTipVisible(visible: true);
			return;
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			texture.SetFillAmount((num - 0.5f) / 0.5f);
		}
		SetClickTipVisible(visible: false);
	}

	private void SetVisible(bool visible)
	{
		if (IsVisible != visible)
		{
			IsVisible = visible;
			SetActive(visible);
			SkillItem?.SetActive(visible);
		}
	}

	private void SetClickTipVisible(bool visible)
	{
		if (ClickTipVisible != visible)
		{
			ClickTipVisible = visible;
			((UUIItem)GetTexture(1)).SetUIActive(visible);
			SkillItem?.SetEnable(visible);
			if (visible)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Full");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Use");
			}
		}
	}
}
