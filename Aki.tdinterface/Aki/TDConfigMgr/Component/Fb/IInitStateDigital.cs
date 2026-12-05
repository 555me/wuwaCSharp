using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitStateDigital : IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitStateDigital Instance;

	public override EInitStateType Type => (EInitStateType)Instance.Type;

	public static IInitStateDigital Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitStateDigital? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitStateDigital
		{
			Instance = instance.Value
		};
	}
}
