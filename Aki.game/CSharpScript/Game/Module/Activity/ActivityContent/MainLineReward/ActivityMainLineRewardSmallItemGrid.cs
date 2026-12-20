using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward;

public class ActivityMainLineRewardSmallItemGrid : SmallItemGrid
{
	private int ItemId;

	private ConditionTaskState CurrentState;

	public void Refresh(int rewardId, ConditionTaskState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		CurrentState = state;
		Nullable config = ConfigMainlineRewardActivityRewardById.GetConfig(rewardId, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			MainlineRewardActivityReward valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.DropId;
		}
		int? num2 = num;
		Nullable config2 = ConfigDropPackageById.GetConfig(num2.Value, true);
		object obj;
		if (!config2.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault2 = config2.GetValueOrDefault();
			obj = valueOrDefault2.DropPreviewIter();
		}
		int num3 = 0;
		int num4 = 0;
		using (IEnumerator<DicIntInt> enumerator = ((IEnumerable<DicIntInt>)obj).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				DicIntInt current = enumerator.Current;
				num3 = current.Key;
				num4 = current.Value;
			}
		}
		if (num3 == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)121, "未找到掉落物id", default(ReadOnlySpan<(string, object)>));
		}
		ItemId = num3;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			ItemConfigId = num3,
			IsRedDotVisible = ((int)state == 1),
			IsReceivableVisible = ((int)state == 1),
			IsReceivedVisible = ((int)state == 2),
			BottomText = num4.ToString()
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)CurrentState != 1 && ItemId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}
}
