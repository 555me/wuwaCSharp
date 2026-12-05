using System;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

internal class OverviewGridItemData : MultiTemplateGridDataBase<IKurotatoMediumItemGridData, WeaponGridItem>
{
	public Action<WeaponGridItem, bool> OnClickCb = (WeaponGridItem _, bool _) =>
	{
	};

	public Func<IKurotatoMediumItemGridData, bool>? IsSelectedCb;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override bool IsNavigable()
	{
		return Data.Type != EKurotatoCardType.None;
	}

	public override WeaponGridItem CreateProxy()
	{
		WeaponGridItem proxy = new WeaponGridItem();
		proxy.OnClickCb = (bool selected) =>
		{
			OnClickCb(proxy, selected);
		};
		proxy.IsSelectedCb = IsSelectedCb;
		return proxy;
	}
}
