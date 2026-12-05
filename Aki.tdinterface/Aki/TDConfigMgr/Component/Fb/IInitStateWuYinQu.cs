using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitStateWuYinQu : IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitStateWuYinQu Instance;

	public override EInitStateType Type => (EInitStateType)Instance.Type;

	public static IInitStateWuYinQu Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitStateWuYinQu? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitStateWuYinQu
		{
			Instance = instance.Value
		};
	}
}
