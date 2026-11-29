using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoActivityOpen : UiViewBase
{
	public KurotatoActivityOpen(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}
