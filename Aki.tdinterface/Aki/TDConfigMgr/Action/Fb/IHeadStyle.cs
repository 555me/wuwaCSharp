using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHeadStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyle Instance;

	public virtual EHeadStyle Type => (EHeadStyle)Instance.Type;

	public static IHeadStyle Create(Aki.UniverseEditor.Interface.Fbs.Action.IHeadStyle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHeadStyle
		{
			Instance = instance.Value
		};
	}
}
