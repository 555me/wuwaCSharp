using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAimPartT
{
	public string BoneName { get; set; }

	public IVectorInfoT Offset { get; set; }

	public int RadiusIn { get; set; }

	public int RadiusOut { get; set; }

	public int RadiusOutOnStart { get; set; }

	public float MobileCorrect { get; set; }

	public float GamePadCorrect { get; set; }

	public IAimPartT()
	{
		BoneName = null;
		Offset = null;
		RadiusIn = 0;
		RadiusOut = 0;
		RadiusOutOnStart = 0;
		MobileCorrect = 0f;
		GamePadCorrect = 0f;
	}
}
