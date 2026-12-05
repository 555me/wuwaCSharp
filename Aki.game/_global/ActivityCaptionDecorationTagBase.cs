using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public abstract class ActivityCaptionDecorationTagBase : UiPanelBase
{
	public abstract UniTask OnCaptionTagRefresh(int activityId);
}
