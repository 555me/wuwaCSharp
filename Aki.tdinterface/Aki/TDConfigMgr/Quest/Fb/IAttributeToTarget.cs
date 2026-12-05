using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAttributeToTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAttributeToTarget Instance;

	public virtual EAttributeToTarget Type => (EAttributeToTarget)Instance.Type;

	public static IAttributeToTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAttributeToTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAttributeToTarget
		{
			Instance = instance.Value
		};
	}
}
