using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISunSpiritDifficultyReduction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISunSpiritDifficultyReduction Instance;

	public virtual int LoseTimes => Instance.LoseTimes;

	public virtual int SubstituteId => Instance.SubstituteId;

	public static ISunSpiritDifficultyReduction Create(Aki.UniverseEditor.Interface.Fbs.Action.ISunSpiritDifficultyReduction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritDifficultyReduction
		{
			Instance = instance.Value
		};
	}
}
