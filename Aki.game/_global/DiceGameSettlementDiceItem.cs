using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameSettlementDiceItem : DiceGameEntryGrid<int>
{
	private enum EComponents
	{
		DiceIconSprite,
		DiceShadeSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		object obj;
		if (rootItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)rootItem).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass())) : null);
		}
		object obj2 = ((obj is UUIButtonComponent) ? obj : null);
		if (obj2 != null)
		{
			((UUISelectableComponent)obj2).SetSelfInteractive(false);
		}
	}

	public override void Refresh(int configId, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		string diceSprite = DiceGamePresentationConfig.GetDiceSprite(configId);
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!string.IsNullOrEmpty(diceSprite));
		}
		if (!string.IsNullOrEmpty(diceSprite))
		{
			SetSpriteByPath(diceSprite, GetSprite(0), setSize: false);
		}
	}
}
