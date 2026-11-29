using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public abstract class TotalTopUpPreviewSubView : UiPanelBase, ITotalTopUpPreviewSubView
{
	public abstract void ShowPreview(ITotalTopUpPreviewViewParam param);
}
