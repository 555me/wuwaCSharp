namespace CSharpScript.Game.Ui;

public class UiViewPending
{
	public UiViewBase View;

	public UiViewBase? NextView;

	public readonly EViewPendingType PendingType = EViewPendingType.Open;

	public CustomPromise<bool> ExecutePromise;

	public UiViewPending(UiViewBase view, EViewPendingType pendingType, UiViewBase? nextView = null)
	{
		View = view;
		PendingType = pendingType;
		NextView = nextView;
		ExecutePromise = new CustomPromise<bool>();
	}

	public bool Equal(UiViewPending other)
	{
		if (View.ViewInfo.Name == other.View.ViewInfo.Name)
		{
			return PendingType == other.PendingType;
		}
		return false;
	}

	public bool IsPairWith(UiViewPending other)
	{
		if (View.ViewInfo.Name != other.View.ViewInfo.Name)
		{
			return false;
		}
		if (PendingType == EViewPendingType.Open && (other.PendingType == EViewPendingType.Close || other.PendingType == EViewPendingType.CloseSilently))
		{
			return true;
		}
		return false;
	}
}
