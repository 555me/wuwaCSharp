namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckPlayerPressButtonT
{
	public ECheckPlayerInputType Type { get; set; }

	public EPlayerButtonType ButtonType { get; set; }

	public ICheckPlayerPressButtonT()
	{
		Type = ECheckPlayerInputType.PressButton;
		ButtonType = EPlayerButtonType.ChallengeAgain;
	}
}
