using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInitStateMagneticStorm : IInitState
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInitStateMagneticStorm Instance;

	public override EInitStateType Type => (EInitStateType)Instance.Type;

	public static IInitStateMagneticStorm Create(Aki.UniverseEditor.Interface.Fbs.Component.IInitStateMagneticStorm? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInitStateMagneticStorm
		{
			Instance = instance.Value
		};
	}
}
