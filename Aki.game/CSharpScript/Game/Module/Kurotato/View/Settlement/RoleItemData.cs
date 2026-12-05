using System;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class RoleItemData : MultiTemplateGridDataBase<int, RoleItem>
{
	public Action<RoleItem, bool> OnClickCb;

	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override RoleItem CreateProxy()
	{
		RoleItem proxy = new RoleItem();
		proxy.OnClickCb = (int roleId) =>
		{
			OnClickCb?.Invoke(proxy, arg2: true);
		};
		return proxy;
	}
}
