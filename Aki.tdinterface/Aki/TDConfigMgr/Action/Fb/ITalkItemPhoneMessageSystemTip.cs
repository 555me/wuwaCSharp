using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemPhoneMessageSystemTip : ITalkItemPhoneMessageBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageSystemTip Instance;

	public override EPhoneMessageType Type => (EPhoneMessageType)Instance.Type;

	public static ITalkItemPhoneMessageSystemTip Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageSystemTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemPhoneMessageSystemTip
		{
			Instance = instance.Value
		};
	}
}
