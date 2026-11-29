namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayMontageT
{
	public int EntityId { get; set; }

	public IActionMontageT ActionMontage { get; set; }

	public string ExpressionMontage { get; set; }

	public string MouthSequence { get; set; }

	public int Duration { get; set; }

	public byte NullMask { get; set; }

	public IPlayMontageT()
	{
		EntityId = 0;
		ActionMontage = null;
		ExpressionMontage = null;
		MouthSequence = null;
		Duration = 0;
		NullMask = 0;
	}
}
