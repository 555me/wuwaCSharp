using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INpcGroupSequenceBindingBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBindingBase Instance;

	public virtual ENpcGroupSequenceBindingType Type => (ENpcGroupSequenceBindingType)Instance.Type;

	public static INpcGroupSequenceBindingBase Create(Aki.UniverseEditor.Interface.Fbs.Action.INpcGroupSequenceBindingBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcGroupSequenceBindingBase
		{
			Instance = instance.Value
		};
	}
}
