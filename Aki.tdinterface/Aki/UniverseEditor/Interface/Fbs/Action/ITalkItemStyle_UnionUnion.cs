using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemStyle_UnionUnion
{
	public ITalkItemStyle_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkItemStyle_UnionUnion()
	{
		Type = ITalkItemStyle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkItemStyleT AsITalkItemStyle()
	{
		return As<ITalkItemStyleT>();
	}

	public static ITalkItemStyle_UnionUnion FromITalkItemStyle(ITalkItemStyleT _italkitemstyle)
	{
		return new ITalkItemStyle_UnionUnion
		{
			Type = ITalkItemStyle_Union.ITalkItemStyle,
			Value = _italkitemstyle
		};
	}

	public ITalkItemStyleInnerVoiceT AsITalkItemStyleInnerVoice()
	{
		return As<ITalkItemStyleInnerVoiceT>();
	}

	public static ITalkItemStyle_UnionUnion FromITalkItemStyleInnerVoice(ITalkItemStyleInnerVoiceT _italkitemstyleinnervoice)
	{
		return new ITalkItemStyle_UnionUnion
		{
			Type = ITalkItemStyle_Union.ITalkItemStyleInnerVoice,
			Value = _italkitemstyleinnervoice
		};
	}

	public ITalkItemStylePhoneSendErrorT AsITalkItemStylePhoneSendError()
	{
		return As<ITalkItemStylePhoneSendErrorT>();
	}

	public static ITalkItemStyle_UnionUnion FromITalkItemStylePhoneSendError(ITalkItemStylePhoneSendErrorT _italkitemstylephonesenderror)
	{
		return new ITalkItemStyle_UnionUnion
		{
			Type = ITalkItemStyle_Union.ITalkItemStylePhoneSendError,
			Value = _italkitemstylephonesenderror
		};
	}

	public ITalkItemStyleSceneUiSubtitleT AsITalkItemStyleSceneUiSubtitle()
	{
		return As<ITalkItemStyleSceneUiSubtitleT>();
	}

	public static ITalkItemStyle_UnionUnion FromITalkItemStyleSceneUiSubtitle(ITalkItemStyleSceneUiSubtitleT _italkitemstylesceneuisubtitle)
	{
		return new ITalkItemStyle_UnionUnion
		{
			Type = ITalkItemStyle_Union.ITalkItemStyleSceneUiSubtitle,
			Value = _italkitemstylesceneuisubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkItemStyle_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkItemStyle_Union.ITalkItemStyle => ITalkItemStyle.Pack(builder, _o.AsITalkItemStyle()).Value, 
			ITalkItemStyle_Union.ITalkItemStyleInnerVoice => ITalkItemStyleInnerVoice.Pack(builder, _o.AsITalkItemStyleInnerVoice()).Value, 
			ITalkItemStyle_Union.ITalkItemStylePhoneSendError => ITalkItemStylePhoneSendError.Pack(builder, _o.AsITalkItemStylePhoneSendError()).Value, 
			ITalkItemStyle_Union.ITalkItemStyleSceneUiSubtitle => ITalkItemStyleSceneUiSubtitle.Pack(builder, _o.AsITalkItemStyleSceneUiSubtitle()).Value, 
			_ => 0, 
		};
	}
}
