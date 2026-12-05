using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CalabashCollectStageItem : GridProxyAbstract<ICalabashDevelopRewardInfoData>
{
	private enum EComponent
	{
		StageText,
		ExpText,
		UnlockItem,
		LockItem
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	public override void Refresh(ICalabashDevelopRewardInfoData data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		text.ShowTextNew(data.Info);
		bool isUnlock = data.IsUnlock;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(isUnlock, ref val);
		UUIText text2 = GetText(1);
		text2.SetText(data.Num.ToString(), true);
		bool isUnlock2 = data.IsUnlock;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(isUnlock2, ref val);
		GetItem(2).SetUIActive(data.IsUnlock);
		GetItem(3).SetUIActive(!data.IsUnlock);
	}
}
