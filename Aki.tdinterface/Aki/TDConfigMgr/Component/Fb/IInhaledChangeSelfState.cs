using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInhaledChangeSelfState : IInhaledPerResultType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInhaledChangeSelfState Instance;

	public override EInhaledPerResultType Type => (EInhaledPerResultType)Instance.Type;

	public virtual string ChangeSelfState => Instance.ChangeSelfState;

	public static IInhaledChangeSelfState Create(Aki.UniverseEditor.Interface.Fbs.Component.IInhaledChangeSelfState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInhaledChangeSelfState
		{
			Instance = instance.Value
		};
	}
}
