using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemPhoneMessageBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageBase Instance;

	public virtual EPhoneMessageType Type => (EPhoneMessageType)Instance.Type;

	public static ITalkItemPhoneMessageBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemPhoneMessageBase
		{
			Instance = instance.Value
		};
	}
}
