using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRadioSystemAdjustClose : IRadioSystemAdjust
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjustClose Instance;

	public override ERadioSystemAdjustType Type => (ERadioSystemAdjustType)Instance.Type;

	public static IRadioSystemAdjustClose Create(Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjustClose? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRadioSystemAdjustClose
		{
			Instance = instance.Value
		};
	}
}
