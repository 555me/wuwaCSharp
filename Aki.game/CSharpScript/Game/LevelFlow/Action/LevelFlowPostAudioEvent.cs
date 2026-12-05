namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowPostAudioEvent : LevelFlowActionBase
{
	private string AudioEventName = string.Empty;

	public LevelFlowPostAudioEvent Init(string audioEventName)
	{
		AudioEventName = audioEventName;
		return this;
	}

	protected override void OnExecute()
	{
		AudioSystem.Instance.PostEvent(AudioEventName);
		FinishExecute(isSuccess: true);
	}
}
