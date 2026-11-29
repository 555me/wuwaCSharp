using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivitySubViewPhantomCollectMonsterItem : UiPanelBase
{
	private class EActivitySubViewPhantomCollectMonsterItem
	{
		public const int BtnSelf = 0;

		public const int TextureMonster = 1;

		public const int RedDotItem = 2;
	}

	public int MonsterId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnSelf));
		BtnBindInfo = list2;
	}

	private void OnClickBtnSelf()
	{
		if (MonsterId != 0)
		{
			CalabashController.Instance.JumpToCalabashCollectTabView(MonsterId);
		}
	}

	public void Refresh(int monsterId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		MonsterId = monsterId;
		PhantomCollectActivity value = (ActivityPhantomCollectConfig.Instance?.GetPhantomCollectConfig(ActivityPhantomCollectController.Instance.ActivityId)).Value;
		value.PhantomActivityImage().TryGetValue(monsterId, out var value2);
		bool phantomIsUnlock = PhantomBattleModel.Instance.GetPhantomIsUnlock(monsterId);
		if (!string.IsNullOrEmpty(value2) & phantomIsUnlock)
		{
			SetTextureByPath(value2, GetTexture(1));
		}
		GetItem(2).SetUIActive(phantomIsUnlock && !CalabashModel.Instance.CheckMonsterIdInRecord(monsterId));
	}
}
