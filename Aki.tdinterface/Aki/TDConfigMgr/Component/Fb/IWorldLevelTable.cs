using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWorldLevelTable : IWorldLevelBonusType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWorldLevelTable Instance;

	public override EWorldLevelBonus Type => (EWorldLevelBonus)Instance.Type;

	public virtual int? WorldLevelBonusId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.WorldLevelBonusId;
		}
	}

	public static IWorldLevelTable Create(Aki.UniverseEditor.Interface.Fbs.Component.IWorldLevelTable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWorldLevelTable
		{
			Instance = instance.Value
		};
	}
}
