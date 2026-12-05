using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelItem : SyncGridProxyAbstract<int>
{
	private enum EComponents
	{
		ToggleRoot,
		TextLevelNum,
		TextLevelName,
		ItemFinishPanel,
		ItemLockPanel,
		ItemRedDot
	}

	public int Id;

	public Action<int> OnClickCb = (int _) =>
	{
	};

	public Func<int, bool> IsSelected = (int _) => false;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int data)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Id = data;
		KurotatoLevelData kurotatoLevelData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoLevelData(Id);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(kurotatoLevelData.Number, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), kurotatoLevelData.Name);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(kurotatoLevelData.IsFinished);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!kurotatoLevelData.IsUnLock);
		}
		bool flag = IsSelected(Id);
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
		if (flag)
		{
			kurotatoLevelData.ReadRedDot();
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(kurotatoLevelData.HasRedDot);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickCb(Id);
	}
}
