using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJianXin : SpecialEnergyBarPointGraduate
{
	private float EffectPercent;

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagCountChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1JianxinMd10011.技能ID.重击.攻"], OnTagCountChange);
	}

	private void OnTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		if (count > 0)
		{
			SlotItem.PlayUseEffectWithPercent(EffectPercent);
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float num = PercentMachine.GetCurPercent();
		if (PercentMachine.GetTargetPercent() == 1f)
		{
			num = 1f;
		}
		IsKeyEnable = num >= Config.DisableKeyOnPercent;
		bool flag = true;
		bool flag2 = false;
		if (!isStart)
		{
			if (num > LastPercent)
			{
				flag2 = num >= 1f;
				flag = !flag2;
			}
			else if (num < LastPercent)
			{
				flag2 = num <= 0f;
				flag = flag2;
			}
		}
		else
		{
			flag = num < 1f;
		}
		SlotItem.UpdatePercentWithVisible(num, flag, flag2, isStart, (flag2 & flag) ? 0f : LastPercent);
		PointItem.UpdatePercentWithVisible(num, !flag, flag2, isStart);
		if (flag2 | isStart)
		{
			foreach (UUIItem graduateItem in GraduateItemList)
			{
				graduateItem.SetUIActive(!flag);
			}
		}
		KeyItem?.RefreshKeyEnable(IsKeyEnable, isStart);
		if (num == 0f)
		{
			EffectPercent = LastPercent;
		}
		LastPercent = num;
	}
}
