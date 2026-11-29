using Aki.Protocol;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarChiXia : SpecialEnergyBarPointGraduate
{
	private const int GRADUATE_ENERGY_NUM = 30;

	protected override void OnInitData()
	{
		base.OnInitData();
		NeedInitSlot = false;
		NeedInitNumItem = true;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1MaxiaofangMd10011.技能标识.移动射击技能持续"], OnTagChange);
	}

	private void OnTagChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			float num = AttributeComponent.GetCurrentValue((EAttributeType)Config.AttributeId) - 30f;
			float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)Config.MaxAttributeId);
			float num2 = 0f;
			if (currentValue > 0f)
			{
				num2 = num / currentValue;
			}
			if (num2 >= 0f)
			{
				SetGraduateItemOffset(0, num2);
				GraduateItemList[0].SetUIActive(true);
			}
			else
			{
				GraduateItemList[0].SetUIActive(false);
			}
		}
		else
		{
			GraduateItemList[0].SetUIActive(false);
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		GraduateItemList[0].SetUIActive(false);
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		PointItem.UpdatePercent(curPercent);
		KeyItem?.RefreshKeyEnable(curPercent >= Config.DisableKeyOnPercent, isStart);
		int num = (int)AttributeComponent.GetCurrentValue((EAttributeType)Config.AttributeId);
		NumItem?.SetNum(num);
	}
}
