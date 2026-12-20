using System;
using UnrealEngine;

internal sealed class DiceGameSettlementScoreEntryPanel : DiceGameScoreEntryPanel
{
	private enum EComponents
	{
		SourceIconTexture = 4,
		TipsText
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.AddRange(new _003C_003Ez__ReadOnlyArray<(int, Type)>(new (int, Type)[2]
		{
			(4, typeof(UUITexture)),
			(5, typeof(UUIText))
		}));
	}

	protected override UUITexture GetSourceIconTexture()
	{
		return GetTexture(4);
	}

	public override void Refresh(DiceGameScoreDisplayData data, bool isSelected, int gridIndex)
	{
		base.Refresh(data, isSelected, gridIndex);
		((UUIItem)GetText(5)).SetUIActive(false);
	}

	public override void Clear()
	{
		base.Clear();
		((UUIItem)GetText(5)).SetUIActive(false);
	}
}
