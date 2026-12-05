using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorDrawHandle : SpringManorGameHandleBase
{
	public override int GetCurrentProgress()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		int? num = SpringManorModel.Instance?.ActivityData?.Id;
		if (!num.HasValue)
		{
			return 0;
		}
		int num2 = 0;
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.Character);
		Brochure value;
		if (val.HasValue)
		{
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				value = val.Value;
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
		Nullable val2 = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.EasterEggBook);
		if (val2.HasValue)
		{
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				value = val2.Value;
				if (num6 >= value.BookItemIdsLength)
				{
					break;
				}
				value = val2.Value;
				int id2 = value.BookItemIds(num5);
				if (SpringManorModel.Instance.ActivityData.GetBookItemStateById(id2) == EBrochureState.Rewarded)
				{
					num2++;
				}
				num5++;
			}
		}
		return num2;
	}

	public override int GetTotalProgress()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		int? num = SpringManorModel.Instance?.ActivityData?.Id;
		if (!num.HasValue)
		{
			return 0;
		}
		SpringManorConfig instance = SpringManorConfig.Instance;
		int? num2;
		Brochure valueOrDefault;
		if (instance == null)
		{
			num2 = null;
		}
		else
		{
			Nullable springManorBrochureByActivityAndType = instance.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.Character);
			if (!springManorBrochureByActivityAndType.HasValue)
			{
				num2 = null;
			}
			else
			{
				valueOrDefault = springManorBrochureByActivityAndType.GetValueOrDefault();
				num2 = valueOrDefault.BookItemIdsLength;
			}
		}
		int? num3 = num2;
		int valueOrDefault2 = num3.GetValueOrDefault();
		SpringManorConfig instance2 = SpringManorConfig.Instance;
		int? num4;
		if (instance2 == null)
		{
			num4 = null;
		}
		else
		{
			Nullable springManorBrochureByActivityAndType = instance2.GetSpringManorBrochureByActivityAndType(num.Value, EBrochureType.EasterEggBook);
			if (!springManorBrochureByActivityAndType.HasValue)
			{
				num4 = null;
			}
			else
			{
				valueOrDefault = springManorBrochureByActivityAndType.GetValueOrDefault();
				num4 = valueOrDefault.BookItemIdsLength;
			}
		}
		num3 = num4;
		int valueOrDefault3 = num3.GetValueOrDefault();
		return valueOrDefault2 + valueOrDefault3;
	}

	public override void EnterGame()
	{
		SpringManorAlbumViewOpenParam param = new SpringManorAlbumViewOpenParam
		{
			OpenTab = EBrochureType.Character
		};
		UiManager.Instance.OpenView(EUiViewName.SpringManorAlbumView, param);
	}

	public override ERedDotName? GetRedDotName()
	{
		return ERedDotName.SpringManorAlbumReward;
	}
}
