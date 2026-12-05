using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuoselaSlotItem : SpecialEnergyBarSlotItem
{
	private class ESlotItemChildType
	{
		public const int FullEffectA = 3;

		public const int FullEffectB = 9;
	}

	private bool IsUlt;

	protected new UUINiagara? GetUiNiagara(int itemType)
	{
		if (itemType == 3 && IsUlt)
		{
			itemType = 9;
		}
		return base.GetUiNiagara(itemType);
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((9, typeof(UUINiagara)));
	}

	public void SetSlotItemUlt(bool ult, bool visible)
	{
		IsUlt = ult;
		if (State == 1)
		{
			((UUIItem)base.GetUiNiagara(3)).SetUIActive(!ult & visible);
			((UUIItem)base.GetUiNiagara(9)).SetUIActive(ult & visible);
		}
		else
		{
			((UUIItem)base.GetUiNiagara(3)).SetUIActive(false);
			((UUIItem)base.GetUiNiagara(9)).SetUIActive(false);
		}
	}
}
