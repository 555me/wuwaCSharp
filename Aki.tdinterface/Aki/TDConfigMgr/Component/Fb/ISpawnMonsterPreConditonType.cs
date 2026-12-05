using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpawnMonsterPreConditonType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPreConditonType Instance;

	public virtual ESpawnMonsterPreCondition Type => (ESpawnMonsterPreCondition)Instance.Type;

	public static ISpawnMonsterPreConditonType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpawnMonsterPreConditonType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpawnMonsterPreConditonType
		{
			Instance = instance.Value
		};
	}
}
