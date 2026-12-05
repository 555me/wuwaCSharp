using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureHandle : SpringManorGameHandleBase
{
	public override int GetCurrentProgress()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int? num = SpringManorModel.Instance?.ActivityData?.Id;
		if (!num.HasValue)
		{
			return 0;
		}
		int num2 = 0;
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.Brochure);
		if (val.HasValue)
		{
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				Brochure value = val.Value;
				if (num4 >= value.BookItemIdsLength)
				{
					break;
				}
				value = val.Value;
				int id = value.BookItemIds(num3);
				if (SpringManorModel.Instance.ActivityData.GetBookItemStateById(id) == EBrochureState.Rewarded)
				{
					num2++;
				}
				num3++;
			}
		}
		return num2;
	}

	public override int GetTotalProgress()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		int? num = SpringManorModel.Instance?.ActivityData?.Id;
		if (!num.HasValue)
		{
			return 0;
		}
		SpringManorConfig instance = SpringManorConfig.Instance;
		int? num2;
		if (instance == null)
		{
			num2 = null;
		}
		else
		{
			Nullable springManorBrochureByActivityAndType = instance.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.Brochure);
			if (!springManorBrochureByActivityAndType.HasValue)
			{
				num2 = null;
			}
			else
			{
				Brochure valueOrDefault = springManorBrochureByActivityAndType.GetValueOrDefault();
				num2 = valueOrDefault.BookItemIdsLength;
			}
		}
		int? num3 = num2;
		return num3.GetValueOrDefault();
	}

	public override void EnterGame()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorBrochureView);
	}

	public override ERedDotName? GetRedDotName()
	{
		return ERedDotName.SpringManorBrochureReward;
	}
}
