using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRadioSystemAdjustResume : IRadioSystemAdjust
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjustResume Instance;

	public override ERadioSystemAdjustType Type => (ERadioSystemAdjustType)Instance.Type;

	public static IRadioSystemAdjustResume Create(Aki.UniverseEditor.Interface.Fbs.Action.IRadioSystemAdjustResume? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRadioSystemAdjustResume
		{
			Instance = instance.Value
		};
	}
}
