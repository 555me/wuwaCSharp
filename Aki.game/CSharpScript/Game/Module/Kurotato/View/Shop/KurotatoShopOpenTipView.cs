using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Kurotato.View.Shop;

public class KurotatoShopOpenTipView : UiViewBase
{
	public KurotatoShopOpenTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}
