using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameBossListPanel : UiPanelBase
{
	private enum EComponents
	{
		ListLayout = 1,
		RowTemplate,
		ProgressText
	}

	private GenericLayout<DiceGameBossListItem, DiceGameBossRowData>? Rows;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<DiceGameBossListItem> gridProxyCreateFunction = () => new DiceGameBossListItem();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Rows = new GenericLayout<DiceGameBossListItem, DiceGameBossRowData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Refresh(List<DiceGameBossRowData> rows)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Rows?.RefreshByData(rows);
		int num = 0;
		foreach (DiceGameBossRowData row in rows)
		{
			DiceGameNpcDungeonSnapshot? easy = row.Easy;
			if (easy != null && (int)easy.ChallengeStatus == 1)
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "PrefabTextItem_861513115_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, rows.Count }));
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(rows.Count > 0);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		Rows?.ClearChildren();
		Rows = null;
	}
}
