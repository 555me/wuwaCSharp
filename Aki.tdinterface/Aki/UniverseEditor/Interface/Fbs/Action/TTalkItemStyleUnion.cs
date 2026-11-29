using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTalkItemStyleUnion
{
	public TTalkItemStyle Type { get; set; }

	public object Value { get; set; }

	public TTalkItemStyleUnion()
	{
		Type = TTalkItemStyle.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkItemStyleInnerVoiceT AsITalkItemStyleInnerVoice()
	{
		return As<ITalkItemStyleInnerVoiceT>();
	}

	public static TTalkItemStyleUnion FromITalkItemStyleInnerVoice(ITalkItemStyleInnerVoiceT _italkitemstyleinnervoice)
	{
		return new TTalkItemStyleUnion
		{
			Type = TTalkItemStyle.ITalkItemStyleInnerVoice,
			Value = _italkitemstyleinnervoice
		};
	}

	public ITalkItemStylePhoneSendErrorT AsITalkItemStylePhoneSendError()
	{
		return As<ITalkItemStylePhoneSendErrorT>();
	}

	public static TTalkItemStyleUnion FromITalkItemStylePhoneSendError(ITalkItemStylePhoneSendErrorT _italkitemstylephonesenderror)
	{
		return new TTalkItemStyleUnion
		{
			Type = TTalkItemStyle.ITalkItemStylePhoneSendError,
			Value = _italkitemstylephonesenderror
		};
	}

	public ITalkItemStyleSceneUiSubtitleT AsITalkItemStyleSceneUiSubtitle()
	{
		return As<ITalkItemStyleSceneUiSubtitleT>();
	}

	public static TTalkItemStyleUnion FromITalkItemStyleSceneUiSubtitle(ITalkItemStyleSceneUiSubtitleT _italkitemstylesceneuisubtitle)
	{
		return new TTalkItemStyleUnion
		{
			Type = TTalkItemStyle.ITalkItemStyleSceneUiSubtitle,
			Value = _italkitemstylesceneuisubtitle
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTalkItemStyleUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTalkItemStyle.ITalkItemStyleInnerVoice => ITalkItemStyleInnerVoice.Pack(builder, _o.AsITalkItemStyleInnerVoice()).Value, 
			TTalkItemStyle.ITalkItemStylePhoneSendError => ITalkItemStylePhoneSendError.Pack(builder, _o.AsITalkItemStylePhoneSendError()).Value, 
			TTalkItemStyle.ITalkItemStyleSceneUiSubtitle => ITalkItemStyleSceneUiSubtitle.Pack(builder, _o.AsITalkItemStyleSceneUiSubtitle()).Value, 
			_ => 0, 
		};
	}
}
