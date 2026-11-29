using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterChooseType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterChooseType Instance;

	public virtual EMonsterChooseType Type => (EMonsterChooseType)Instance.Type;

	public static IMonsterChooseType Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterChooseType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterChooseType
		{
			Instance = instance.Value
		};
	}
}
