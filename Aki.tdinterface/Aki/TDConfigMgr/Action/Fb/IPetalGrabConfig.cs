using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPetalGrabConfig : ISportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabConfig Instance;

	public override ESportStateType Type => (ESportStateType)Instance.Type;

	public virtual int FirstGrabEntityId => Instance.FirstGrabEntityId;

	public static IPetalGrabConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalGrabConfig
		{
			Instance = instance.Value
		};
	}
}
