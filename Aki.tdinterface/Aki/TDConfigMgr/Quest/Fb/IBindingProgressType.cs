using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IBindingProgressType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IBindingProgressType Instance;

	public virtual EBindingProgressType Type => (EBindingProgressType)Instance.Type;

	public static IBindingProgressType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IBindingProgressType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBindingProgressType
		{
			Instance = instance.Value
		};
	}
}
