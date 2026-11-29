using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemPhoneMessageVoice : ITalkItemPhoneMessageBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageVoice Instance;

	public override EPhoneMessageType Type => (EPhoneMessageType)Instance.Type;

	public virtual EPhoneMessageVoicePushCondition? PushCondition
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EPhoneMessageVoicePushCondition)Instance.PushCondition;
		}
	}

	public virtual bool? AutoPlay
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AutoPlay;
		}
	}

	public static ITalkItemPhoneMessageVoice Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageVoice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemPhoneMessageVoice
		{
			Instance = instance.Value
		};
	}
}
