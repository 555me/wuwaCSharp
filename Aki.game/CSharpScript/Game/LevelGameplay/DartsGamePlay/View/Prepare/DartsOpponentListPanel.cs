using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

internal class DartsOpponentListPanel : UiPanelBase
{
	private GenericLayout<DartsOpponentItem, DartsOpponentDisplayData>? Layout;

	private readonly List<DartsOpponentDisplayData> CachedOpponents = new List<DartsOpponentDisplayData>();

	private string? CachedSelectedOpponentId;

	public Action<string>? SelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<DartsOpponentItem> gridProxyCreateFunction = CreateOpponentItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Layout = new GenericLayout<DartsOpponentItem, DartsOpponentDisplayData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh(IReadOnlyList<DartsOpponentDisplayData> opponents, string selectedOpponentId)
	{
		bool flag = CachedSelectedOpponentId != selectedOpponentId;
		if (flag && CachedOpponents.Count == opponents.Count && CachedOpponents.Count > 0)
		{
			CachedSelectedOpponentId = selectedOpponentId;
			Layout?.SelectGridProxyByKey(selectedOpponentId);
			return;
		}
		bool flag2 = CachedOpponents.Count != opponents.Count;
		if (!flag2)
		{
			for (int i = 0; i < opponents.Count; i++)
			{
				if (CachedOpponents[i] != opponents[i])
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2 || flag)
		{
			CachedSelectedOpponentId = selectedOpponentId;
			CachedOpponents.Clear();
			CachedOpponents.AddRange(opponents);
			Layout?.RefreshByData(opponents, () =>
			{
				Layout?.SelectGridProxyByKey(selectedOpponentId);
			});
		}
	}

	private DartsOpponentItem CreateOpponentItem()
	{
		return new DartsOpponentItem
		{
			SelectCallback = SelectCallback
		};
	}
}
