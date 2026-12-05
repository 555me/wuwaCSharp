using CSharpScript.Game.Ui;

public abstract class BlackScreenViewBase : UiPanelBase
{
	private CustomPromise? ShowPromiseInternal;

	private CustomPromise? HidePromiseInternal;

	public CustomPromise? ShowPromise => ShowPromiseInternal;

	public CustomPromise? HidePromise => HidePromiseInternal;

	protected void CreateShowPromise()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		ShowPromiseInternal = new CustomPromise();
	}

	protected void FinishShowPromise()
	{
		ShowPromiseInternal.SetResult();
	}

	protected void CreateHidePromise()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		HidePromiseInternal = new CustomPromise();
	}

	protected void FinishHidePromise()
	{
		HidePromiseInternal.SetResult();
	}

	protected void ResetPromiseData()
	{
		ShowPromiseInternal = null;
		HidePromiseInternal = null;
	}

	public abstract void ShowTemp(string showAnimType, string colorType);

	public abstract void HideTemp(string hideAnimType);

	public virtual void CompleteShowImmediately()
	{
	}
}
