namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionMontageT
{
	public EActionMontageType MontageType { get; set; }

	public string Path { get; set; }

	public IActionMontageT()
	{
		MontageType = EActionMontageType.Normal;
		Path = null;
	}
}
