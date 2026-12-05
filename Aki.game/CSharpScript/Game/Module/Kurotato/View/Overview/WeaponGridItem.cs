using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.View.Components;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

internal class WeaponGridItem : SyncGridProxyAbstract<IKurotatoMediumItemGridData>
{
	private enum EGridComp
	{
		GridItem,
		PanelEmpty
	}

	public IKurotatoMediumItemGridData Data;

	private readonly KurotatoWeaponMediumItemGrid GridItem = new KurotatoWeaponMediumItemGrid();

	public Action<bool>? OnClickCb;

	public Func<IKurotatoMediumItemGridData, bool>? IsSelectedCb;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GridItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
	}

	public void SetSelected(bool selected, bool force = false)
	{
		GridItem.Refresh(Data);
		GridItem.SetSelected(selected, force);
	}

	public override void Refresh(IKurotatoMediumItemGridData data)
	{
		Data = data;
		bool flag = data.Type == EKurotatoCardType.None;
		GetItem(0).SetUIActive(!flag);
		GetItem(1).SetUIActive(flag);
		if (flag)
		{
			SetSelected(selected: false, force: true);
			return;
		}
		GridItem.Refresh(data);
		SetSelected(IsSelectedCb?.Invoke(data) ?? false, force: true);
		GridItem.BindCallback((EToggleState state) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			OnClickCb?.Invoke((int)state == 1);
		});
	}
}
