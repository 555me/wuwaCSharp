using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideWorldMonsterAndMonsterTreasure : IHideRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldMonsterAndMonsterTreasure Instance;

	public override EHideType Type => (EHideType)Instance.Type;

	public static IHideWorldMonsterAndMonsterTreasure Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldMonsterAndMonsterTreasure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasure
		{
			Instance = instance.Value
		};
	}
}
