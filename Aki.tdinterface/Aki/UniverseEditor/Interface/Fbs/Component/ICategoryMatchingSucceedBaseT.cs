namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingSucceedBaseT
{
	public bool IsSilent { get; set; }

	public bool IsDestroy { get; set; }

	public bool SyncAdsorbatePerformance { get; set; }

	public string ChangeSelfState { get; set; }

	public IEntityStateT ChangeItemState { get; set; }

	public int DelayDischarge { get; set; }

	public IEntityStateT ChangeItemStateAfterDischarged { get; set; }

	public string ChangeSelfStateAfterDischarged { get; set; }

	public byte NullMask { get; set; }

	public ICategoryMatchingSucceedBaseT()
	{
		IsSilent = false;
		IsDestroy = false;
		SyncAdsorbatePerformance = false;
		ChangeSelfState = null;
		ChangeItemState = null;
		DelayDischarge = 0;
		ChangeItemStateAfterDischarged = null;
		ChangeSelfStateAfterDischarged = null;
		NullMask = 0;
	}
}
