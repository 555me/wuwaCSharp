using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISaveConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISaveConfigType Instance;

	public virtual ESaveConfig Type => (ESaveConfig)Instance.Type;

	public static ISaveConfigType Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISaveConfigType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISaveConfigType
		{
			Instance = instance.Value
		};
	}
}
