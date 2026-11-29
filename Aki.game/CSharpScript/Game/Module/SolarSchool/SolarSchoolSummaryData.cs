using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSummaryData
{
	private readonly Dictionary<ESolarSchoolSecondAttr, int> AttrChanges = new Dictionary<ESolarSchoolSecondAttr, int>();

	public int CompletedNoticeCount { get; private set; }

	public int ManualPurchaseCount { get; private set; }

	public int GetAttrChange(ESolarSchoolSecondAttr attr)
	{
		return AttrChanges.GetValueOrDefault(attr, 0);
	}

	public void AddAttrChange(ESolarSchoolSecondAttr attr, int value)
	{
		long value2 = (long)GetAttrChange(attr) + (long)value;
		SetAttrChange(attr, (int)Math.Clamp(value2, -2147483648L, 2147483647L));
	}

	public void AddCompletedNoticeCount(int count)
	{
		CompletedNoticeCount = (int)Math.Clamp((long)CompletedNoticeCount + (long)count, 0L, 2147483647L);
	}

	public void AddManualPurchaseCount(int count)
	{
		ManualPurchaseCount = (int)Math.Clamp((long)ManualPurchaseCount + (long)count, 0L, 2147483647L);
	}

	public void Add(SolarSchoolSummaryData data)
	{
		ESolarSchoolSecondAttr[] summaryAttrs = SolarSchoolDefine.SummaryAttrs;
		foreach (ESolarSchoolSecondAttr attr in summaryAttrs)
		{
			AddAttrChange(attr, data.GetAttrChange(attr));
		}
		AddCompletedNoticeCount(data.CompletedNoticeCount);
		AddManualPurchaseCount(data.ManualPurchaseCount);
	}

	public void Clear()
	{
		AttrChanges.Clear();
		CompletedNoticeCount = 0;
		ManualPurchaseCount = 0;
	}

	private void SetAttrChange(ESolarSchoolSecondAttr attr, int value)
	{
		if (value == 0)
		{
			AttrChanges.Remove(attr);
		}
		else
		{
			AttrChanges[attr] = value;
		}
	}
}
