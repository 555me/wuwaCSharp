namespace CSharpScript.Game.Ui;

public interface IUiViewInfoForTimeDilation
{
	float TimeDilation { get; set; }

	int ViewId { get; set; }

	EUiViewName? DebugName { get; set; }

	string Reason { get; set; }
}
