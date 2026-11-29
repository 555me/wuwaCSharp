using System;

namespace CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;

public class KurotatoLevelItemTemplateData : MultiTemplateGridDataBase<int, KurotatoLevelItem>
{
	public Action<int, int> OnClickCb = (int _, int _) =>
	{
	};

	public Func<int, bool> IsSelected = (int _) => false;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override KurotatoLevelItem CreateProxy()
	{
		KurotatoLevelItem proxy = new KurotatoLevelItem();
		proxy.OnClickCb = (int id) =>
		{
			OnClickCb(id, proxy.GridIndex);
		};
		proxy.IsSelected = IsSelected;
		return proxy;
	}
}
