using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPhoneMessageTypeUnion
{
	public TPhoneMessageType Type { get; set; }

	public object Value { get; set; }

	public TPhoneMessageTypeUnion()
	{
		Type = TPhoneMessageType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkItemPhoneMessageAttachmentT AsITalkItemPhoneMessageAttachment()
	{
		return As<ITalkItemPhoneMessageAttachmentT>();
	}

	public static TPhoneMessageTypeUnion FromITalkItemPhoneMessageAttachment(ITalkItemPhoneMessageAttachmentT _italkitemphonemessageattachment)
	{
		return new TPhoneMessageTypeUnion
		{
			Type = TPhoneMessageType.ITalkItemPhoneMessageAttachment,
			Value = _italkitemphonemessageattachment
		};
	}

	public ITalkItemPhoneMessageEmojiT AsITalkItemPhoneMessageEmoji()
	{
		return As<ITalkItemPhoneMessageEmojiT>();
	}

	public static TPhoneMessageTypeUnion FromITalkItemPhoneMessageEmoji(ITalkItemPhoneMessageEmojiT _italkitemphonemessageemoji)
	{
		return new TPhoneMessageTypeUnion
		{
			Type = TPhoneMessageType.ITalkItemPhoneMessageEmoji,
			Value = _italkitemphonemessageemoji
		};
	}

	public ITalkItemPhoneMessageSystemTipT AsITalkItemPhoneMessageSystemTip()
	{
		return As<ITalkItemPhoneMessageSystemTipT>();
	}

	public static TPhoneMessageTypeUnion FromITalkItemPhoneMessageSystemTip(ITalkItemPhoneMessageSystemTipT _italkitemphonemessagesystemtip)
	{
		return new TPhoneMessageTypeUnion
		{
			Type = TPhoneMessageType.ITalkItemPhoneMessageSystemTip,
			Value = _italkitemphonemessagesystemtip
		};
	}

	public ITalkItemPhoneMessageVoiceT AsITalkItemPhoneMessageVoice()
	{
		return As<ITalkItemPhoneMessageVoiceT>();
	}

	public static TPhoneMessageTypeUnion FromITalkItemPhoneMessageVoice(ITalkItemPhoneMessageVoiceT _italkitemphonemessagevoice)
	{
		return new TPhoneMessageTypeUnion
		{
			Type = TPhoneMessageType.ITalkItemPhoneMessageVoice,
			Value = _italkitemphonemessagevoice
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhoneMessageTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhoneMessageType.ITalkItemPhoneMessageAttachment => ITalkItemPhoneMessageAttachment.Pack(builder, _o.AsITalkItemPhoneMessageAttachment()).Value, 
			TPhoneMessageType.ITalkItemPhoneMessageEmoji => ITalkItemPhoneMessageEmoji.Pack(builder, _o.AsITalkItemPhoneMessageEmoji()).Value, 
			TPhoneMessageType.ITalkItemPhoneMessageSystemTip => ITalkItemPhoneMessageSystemTip.Pack(builder, _o.AsITalkItemPhoneMessageSystemTip()).Value, 
			TPhoneMessageType.ITalkItemPhoneMessageVoice => ITalkItemPhoneMessageVoice.Pack(builder, _o.AsITalkItemPhoneMessageVoice()).Value, 
			_ => 0, 
		};
	}
}
