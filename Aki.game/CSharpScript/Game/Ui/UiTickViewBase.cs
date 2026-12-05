namespace CSharpScript.Game.Ui;

public class UiTickViewBase : UiViewBase, IPanelTickInterface
{
	public UiTickViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeShowImplementImplement()
	{
		UiManager.Instance.AddTickView(this);
	}

	protected override void OnAfterHideImplementImplement()
	{
		UiManager.Instance.RemoveTickView(this);
	}

	public void Tick(float delta)
	{
		OnTick(delta);
	}

	public void AfterTick(float delta)
	{
		OnAfterTick(delta);
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnAfterTick(float delta)
	{
	}
}
