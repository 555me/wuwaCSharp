using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitStateBirth : IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitStateBirth Instance;

	public override EInitStateType Type => (EInitStateType)Instance.Type;

	public virtual string BirthTag => Instance.BirthTag;

	public static IInitStateBirth Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitStateBirth? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitStateBirth
		{
			Instance = instance.Value
		};
	}
}
