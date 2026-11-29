using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyle Instance;

	public virtual ETalkItemStyle Type => (ETalkItemStyle)Instance.Type;

	public static ITalkItemStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemStyle
		{
			Instance = instance.Value
		};
	}
}
