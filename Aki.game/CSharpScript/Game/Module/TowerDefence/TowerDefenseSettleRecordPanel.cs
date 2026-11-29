using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseSettleRecordPanel : UiPanelBase
{
	private class ERecordComponent
	{
		public const int TitleTxt = 0;

		public const int NumTxt = 1;

		public const int NewRecordItem = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void SetTitleById(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
	}

	public void SetTitleOnly(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
		((UUIItem)GetText(1)).SetUIActive(false);
		GetItem(2).SetUIActive(false);
	}

	public void SetRecord(string record, bool isNewRecord)
	{
		GetText(1).SetText(record, true);
		GetItem(2).SetUIActive(isNewRecord);
	}

	public void SetRecordRolling(int record, bool isNewRecord)
	{
		GetText(1).SetText(record.ToString(), true);
		GetItem(2).SetUIActive(isNewRecord);
	}
}
