using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRadioSystemAdjust
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjust Instance;

	public virtual ERadioSystemAdjustType Type => (ERadioSystemAdjustType)Instance.Type;

	public static IRadioSystemAdjust Create(Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjust? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRadioSystemAdjust
		{
			Instance = instance.Value
		};
	}
}
