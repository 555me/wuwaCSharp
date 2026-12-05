using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientModifyTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientModifyTarget Instance;

	public virtual EClientModifyTargetType Type => (EClientModifyTargetType)Instance.Type;

	public static IClientModifyTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientModifyTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientModifyTarget
		{
			Instance = instance.Value
		};
	}
}
