namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoTimeStopParticipant
{
	bool PausedByTimeStop { get; set; }

	void PauseByTimeStop();

	void ResumeByTimeStop();

	void CancelByTimeStop(string reason);
}
