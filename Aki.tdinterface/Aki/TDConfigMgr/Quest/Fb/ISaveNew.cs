using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISaveNew : ISaveConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISaveNew Instance;

	public override ESaveConfig Type => (ESaveConfig)Instance.Type;

	public static ISaveNew Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISaveNew? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISaveNew
		{
			Instance = instance.Value
		};
	}
}
