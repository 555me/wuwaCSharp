using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechStuntConfigType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntConfigType Instance;

	public virtual EMechStuntType Type => (EMechStuntType)Instance.Type;

	public static IMechStuntConfigType Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechStuntConfigType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechStuntConfigType
		{
			Instance = instance.Value
		};
	}
}
