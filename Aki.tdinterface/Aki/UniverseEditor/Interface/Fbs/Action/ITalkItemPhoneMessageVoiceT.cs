namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageVoiceT
{
	public EPhoneMessageType Type { get; set; }

	public EPhoneMessageVoicePushCondition PushCondition { get; set; }

	public bool AutoPlay { get; set; }

	public byte NullMask { get; set; }

	public ITalkItemPhoneMessageVoiceT()
	{
		Type = EPhoneMessageType.Voice;
		PushCondition = EPhoneMessageVoicePushCondition.PlayVoice;
		AutoPlay = false;
		NullMask = 0;
	}
}
