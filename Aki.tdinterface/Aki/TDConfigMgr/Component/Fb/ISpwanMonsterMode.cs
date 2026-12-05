using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpwanMonsterMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpwanMonsterMode Instance;

	public virtual ESpawnMonsterConstraint Type => (ESpawnMonsterConstraint)Instance.Type;

	public static ISpwanMonsterMode Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpwanMonsterMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpwanMonsterMode
		{
			Instance = instance.Value
		};
	}
}
