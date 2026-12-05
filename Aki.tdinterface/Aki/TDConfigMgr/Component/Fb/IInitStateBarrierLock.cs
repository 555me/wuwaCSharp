using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitStateBarrierLock : IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitStateBarrierLock Instance;

	public override EInitStateType Type => (EInitStateType)Instance.Type;

	public static IInitStateBarrierLock Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitStateBarrierLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitStateBarrierLock
		{
			Instance = instance.Value
		};
	}
}
