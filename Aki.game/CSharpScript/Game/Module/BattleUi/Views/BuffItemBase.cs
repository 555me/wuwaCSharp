using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class BuffItemBase : UiPanelBase
{
	public abstract void Activate(GameplayCue buffCueConfig, IActiveBuff? buff, bool playAnim = false, int buffNum = 0);

	public virtual void SetNum(int num)
	{
	}

	public abstract void Tick(float delta);

	public abstract bool TickHiding(float delta);

	public abstract void Deactivate();

	public abstract void DeactivateWithCloseAnim();

	public virtual void PlayAddBuffAnim()
	{
	}
}
