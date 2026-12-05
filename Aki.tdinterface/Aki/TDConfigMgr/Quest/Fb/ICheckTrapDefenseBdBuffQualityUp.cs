using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckTrapDefenseBdBuffQualityUp : ICheckTrapDefenseEventBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseBdBuffQualityUp Instance;

	public override ECheckTrapDefenseEvent Type => (ECheckTrapDefenseEvent)Instance.Type;

	public static ICheckTrapDefenseBdBuffQualityUp Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckTrapDefenseBdBuffQualityUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckTrapDefenseBdBuffQualityUp
		{
			Instance = instance.Value
		};
	}
}
