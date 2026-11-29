namespace CSharpScript.Game.Module.SolarSchool;

public interface ISolarSchoolScratchTicketViewHandler
{
	SolarSchoolScratchTicketData? GetData();

	void OnViewReady(SolarSchoolScratchTicketView view);

	void OnCellClicked(int index);

	void OnRevealAnimFinished();

	void OnRequestClose();

	void OnViewClosed();
}
