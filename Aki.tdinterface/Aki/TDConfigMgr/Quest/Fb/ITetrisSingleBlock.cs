using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisSingleBlock
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleBlock Instance;

	public virtual string StyleName => Instance.StyleName;

	public static ITetrisSingleBlock Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisSingleBlock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisSingleBlock
		{
			Instance = instance.Value
		};
	}
}
