namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IMontageConfigT
{
	public int Id { get; set; }

	public string ActionMontage { get; set; }

	public string ExpressionMontage { get; set; }

	public string MouthSequence { get; set; }

	public string InitState { get; set; }

	public string EndState { get; set; }

	public bool DisableBlinkCurve { get; set; }

	public string MaleVariant { get; set; }

	public byte NullMask { get; set; }

	public IMontageConfigT()
	{
		Id = 0;
		ActionMontage = null;
		ExpressionMontage = null;
		MouthSequence = null;
		InitState = null;
		EndState = null;
		DisableBlinkCurve = false;
		MaleVariant = null;
		NullMask = 0;
	}
}
