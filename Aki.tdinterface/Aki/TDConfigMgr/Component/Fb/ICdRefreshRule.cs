using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICdRefreshRule : IRefreshRule
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICdRefreshRule Instance;

	public override ERefreshRule Type => (ERefreshRule)Instance.Type;

	public virtual int Cd => Instance.Cd;

	public static ICdRefreshRule Create(Aki.UniverseEditor.Interface.Fbs.Component.ICdRefreshRule? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICdRefreshRule
		{
			Instance = instance.Value
		};
	}
}
