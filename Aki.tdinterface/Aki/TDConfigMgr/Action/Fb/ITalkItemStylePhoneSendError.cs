using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemStylePhoneSendError : ITalkItemStyle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStylePhoneSendError Instance;

	public override ETalkItemStyle Type => (ETalkItemStyle)Instance.Type;

	public static ITalkItemStylePhoneSendError Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemStylePhoneSendError? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemStylePhoneSendError
		{
			Instance = instance.Value
		};
	}
}
