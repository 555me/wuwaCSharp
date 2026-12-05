namespace CSharpScript.Game.Ui;

public class UiViewInfoForTimeDilation : IUiViewInfoForTimeDilation
{
	public float TimeDilation { get; set; }

	public int ViewId { get; set; }

	public EUiViewName? DebugName { get; set; }

	public string Reason { get; set; }
}
