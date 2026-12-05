using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonComponentModel;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonRankTimeItem : UiPanelBase
{
	private enum EComponentDefine
	{
		Button,
		Content
	}

	public RankTimeItemModelBase ItemModel;

	protected override void OnRegisterComponent()
	{
		ItemModel = (OpenParam as RankTimeItemModelBase) ?? throw new ArgumentNullException("OpenParam");
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ItemModel.ButtonClick));
		BtnBindInfo = list2;
	}

	public void Refresh()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		TableTextArgNew content = ItemModel.GetContent();
		LguiUtil.Instance.SetLocalTextNew(GetText(1), content.TextKey, content.Params);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(true);
	}
}
