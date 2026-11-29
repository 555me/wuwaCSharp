using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageBase_UnionUnion
{
	public ITalkItemPhoneMessageBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkItemPhoneMessageBase_UnionUnion()
	{
		Type = ITalkItemPhoneMessageBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkItemPhoneMessageBaseT AsITalkItemPhoneMessageBase()
	{
		return As<ITalkItemPhoneMessageBaseT>();
	}

	public static ITalkItemPhoneMessageBase_UnionUnion FromITalkItemPhoneMessageBase(ITalkItemPhoneMessageBaseT _italkitemphonemessagebase)
	{
		return new ITalkItemPhoneMessageBase_UnionUnion
		{
			Type = ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageBase,
			Value = _italkitemphonemessagebase
		};
	}

	public ITalkItemPhoneMessageVoiceT AsITalkItemPhoneMessageVoice()
	{
		return As<ITalkItemPhoneMessageVoiceT>();
	}

	public static ITalkItemPhoneMessageBase_UnionUnion FromITalkItemPhoneMessageVoice(ITalkItemPhoneMessageVoiceT _italkitemphonemessagevoice)
	{
		return new ITalkItemPhoneMessageBase_UnionUnion
		{
			Type = ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageVoice,
			Value = _italkitemphonemessagevoice
		};
	}

	public ITalkItemPhoneMessageEmojiT AsITalkItemPhoneMessageEmoji()
	{
		return As<ITalkItemPhoneMessageEmojiT>();
	}

	public static ITalkItemPhoneMessageBase_UnionUnion FromITalkItemPhoneMessageEmoji(ITalkItemPhoneMessageEmojiT _italkitemphonemessageemoji)
	{
		return new ITalkItemPhoneMessageBase_UnionUnion
		{
			Type = ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageEmoji,
			Value = _italkitemphonemessageemoji
		};
	}

	public ITalkItemPhoneMessageAttachmentT AsITalkItemPhoneMessageAttachment()
	{
		return As<ITalkItemPhoneMessageAttachmentT>();
	}

	public static ITalkItemPhoneMessageBase_UnionUnion FromITalkItemPhoneMessageAttachment(ITalkItemPhoneMessageAttachmentT _italkitemphonemessageattachment)
	{
		return new ITalkItemPhoneMessageBase_UnionUnion
		{
			Type = ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageAttachment,
			Value = _italkitemphonemessageattachment
		};
	}

	public ITalkItemPhoneMessageSystemTipT AsITalkItemPhoneMessageSystemTip()
	{
		return As<ITalkItemPhoneMessageSystemTipT>();
	}

	public static ITalkItemPhoneMessageBase_UnionUnion FromITalkItemPhoneMessageSystemTip(ITalkItemPhoneMessageSystemTipT _italkitemphonemessagesystemtip)
	{
		return new ITalkItemPhoneMessageBase_UnionUnion
		{
			Type = ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageSystemTip,
			Value = _italkitemphonemessagesystemtip
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkItemPhoneMessageBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageBase => ITalkItemPhoneMessageBase.Pack(builder, _o.AsITalkItemPhoneMessageBase()).Value, 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageVoice => ITalkItemPhoneMessageVoice.Pack(builder, _o.AsITalkItemPhoneMessageVoice()).Value, 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageEmoji => ITalkItemPhoneMessageEmoji.Pack(builder, _o.AsITalkItemPhoneMessageEmoji()).Value, 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageAttachment => ITalkItemPhoneMessageAttachment.Pack(builder, _o.AsITalkItemPhoneMessageAttachment()).Value, 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageSystemTip => ITalkItemPhoneMessageSystemTip.Pack(builder, _o.AsITalkItemPhoneMessageSystemTip()).Value, 
			_ => 0, 
		};
	}
}
