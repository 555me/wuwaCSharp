using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleDefendCreatureView : BattleEntityChildView
{
	private enum EChildComponentType
	{
		TextDescription,
		TextProgress,
		TextAddProgress,
		SpriteYes,
		SpriteNo,
		PanelState
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		LguiUtil.Instance.SetLocalText(GetText(0), "InstanceDungeonDefendCreatureTips");
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		SetHpPercentageText(1f);
	}

	protected override void AddEntityEvents(Entity entity)
	{
		ListenForAttributeChanged(entity, (EAttributeType)3, OnDefendCreatureHealthChanged);
	}

	private void SetHpPercentageText(float percentage)
	{
		string text = (percentage * 100f).ToString("F0");
		LguiUtil.Instance.SetLocalText(GetText(1), "InstanceDungeonDefendCreatureNumber", new _003C_003Ez__ReadOnlySingleElementList<object>(text + "%"));
	}

	private void OnDefendCreatureHealthChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		if (IsValid())
		{
			BaseAttributeComponent component = GetEntity().GetComponent<BaseAttributeComponent>();
			float currentValue = component.GetCurrentValue((EAttributeType)3);
			float currentValue2 = component.GetCurrentValue((EAttributeType)2);
			float hpPercentageText = ((currentValue2 > 0f) ? (currentValue / currentValue2) : 0f);
			SetHpPercentageText(hpPercentageText);
		}
	}
}
