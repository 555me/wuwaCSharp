using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlElementalBoxCapture : IControlElementalBoxTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxCapture Instance;

	public override EControlElementalBoxType Type => (EControlElementalBoxType)Instance.Type;

	public virtual string? CaptureCompleteSeq => Instance.CaptureCompleteSeq;

	public static IControlElementalBoxCapture Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxCapture? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlElementalBoxCapture
		{
			Instance = instance.Value
		};
	}
}
