using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityPinball : AnniversarySubActivityDataBase
{
	private ActivityBaseData? ActivityDataCache;

	private int TotalCount;

	public ActivityBaseData? ActivityData
	{
		get
		{
			if (ActivityDataCache == null)
			{
				ActivityDataCache = GetActivityData();
			}
			return ActivityDataCache;
		}
	}

	public AnniversarySubActivityPinball(int id)
		: base(id)
	{
	}

	public void ClickOpenView()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData != null && ActivityData.IsUnLock())
		{
			UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenMainRootView());
		}
	}

	public bool GetNewChapter()
	{
		_ = ActivityData;
		return false;
	}

	public long GetNextLockedChapterTime()
	{
		_ = ActivityData;
		return 0L;
	}

	public override (int, int) GetCurrentProgress()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		int item = 0;
		if (TotalCount == 0)
		{
			IReadOnlyList<PinballTask> configList = ConfigPinballTaskAll.GetConfigList(true);
			if (configList != null)
			{
				foreach (PinballTask item2 in configList)
				{
					PinballTask current = item2;
					if (current.DropId <= 0)
					{
						continue;
					}
					Nullable config = ConfigDropPackageById.GetConfig(current.DropId, true);
					if (!config.HasValue)
					{
						continue;
					}
					DropPackage value = config.Value;
					foreach (DicIntInt item3 in value.DropPreviewIter())
					{
						DicIntInt current2 = item3;
						if (current2.Key == 74)
						{
							TotalCount += current2.Value;
						}
					}
				}
			}
		}
		return (item, TotalCount);
	}
}
