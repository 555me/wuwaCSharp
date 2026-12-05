using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTalkOptionParamUnion
{
	public TTalkOptionParam Type { get; set; }

	public object Value { get; set; }

	public TTalkOptionParamUnion()
	{
		Type = TTalkOptionParam.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkOptionPhoneMessageEmojiT AsITalkOptionPhoneMessageEmoji()
	{
		return As<ITalkOptionPhoneMessageEmojiT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionPhoneMessageEmoji(ITalkOptionPhoneMessageEmojiT _italkoptionphonemessageemoji)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionPhoneMessageEmoji,
			Value = _italkoptionphonemessageemoji
		};
	}

	public ITalkOptionQteFailedT AsITalkOptionQteFailed()
	{
		return As<ITalkOptionQteFailedT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionQteFailed(ITalkOptionQteFailedT _italkoptionqtefailed)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionQteFailed,
			Value = _italkoptionqtefailed
		};
	}

	public ITalkOptionQteFailedDelayExecT AsITalkOptionQteFailedDelayExec()
	{
		return As<ITalkOptionQteFailedDelayExecT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionQteFailedDelayExec(ITalkOptionQteFailedDelayExecT _italkoptionqtefaileddelayexec)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionQteFailedDelayExec,
			Value = _italkoptionqtefaileddelayexec
		};
	}

	public ITalkOptionQteSucceedT AsITalkOptionQteSucceed()
	{
		return As<ITalkOptionQteSucceedT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionQteSucceed(ITalkOptionQteSucceedT _italkoptionqtesucceed)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionQteSucceed,
			Value = _italkoptionqtesucceed
		};
	}

	public ITalkOptionQteSucceedDelayExecT AsITalkOptionQteSucceedDelayExec()
	{
		return As<ITalkOptionQteSucceedDelayExecT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionQteSucceedDelayExec(ITalkOptionQteSucceedDelayExecT _italkoptionqtesucceeddelayexec)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionQteSucceedDelayExec,
			Value = _italkoptionqtesucceeddelayexec
		};
	}

	public ITalkOptionRogueRandomEventT AsITalkOptionRogueRandomEvent()
	{
		return As<ITalkOptionRogueRandomEventT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionRogueRandomEvent(ITalkOptionRogueRandomEventT _italkoptionroguerandomevent)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionRogueRandomEvent,
			Value = _italkoptionroguerandomevent
		};
	}

	public ITalkOptionVisualNovelT AsITalkOptionVisualNovel()
	{
		return As<ITalkOptionVisualNovelT>();
	}

	public static TTalkOptionParamUnion FromITalkOptionVisualNovel(ITalkOptionVisualNovelT _italkoptionvisualnovel)
	{
		return new TTalkOptionParamUnion
		{
			Type = TTalkOptionParam.ITalkOptionVisualNovel,
			Value = _italkoptionvisualnovel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTalkOptionParamUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTalkOptionParam.ITalkOptionPhoneMessageEmoji => ITalkOptionPhoneMessageEmoji.Pack(builder, _o.AsITalkOptionPhoneMessageEmoji()).Value, 
			TTalkOptionParam.ITalkOptionQteFailed => ITalkOptionQteFailed.Pack(builder, _o.AsITalkOptionQteFailed()).Value, 
			TTalkOptionParam.ITalkOptionQteFailedDelayExec => ITalkOptionQteFailedDelayExec.Pack(builder, _o.AsITalkOptionQteFailedDelayExec()).Value, 
			TTalkOptionParam.ITalkOptionQteSucceed => ITalkOptionQteSucceed.Pack(builder, _o.AsITalkOptionQteSucceed()).Value, 
			TTalkOptionParam.ITalkOptionQteSucceedDelayExec => ITalkOptionQteSucceedDelayExec.Pack(builder, _o.AsITalkOptionQteSucceedDelayExec()).Value, 
			TTalkOptionParam.ITalkOptionRogueRandomEvent => ITalkOptionRogueRandomEvent.Pack(builder, _o.AsITalkOptionRogueRandomEvent()).Value, 
			TTalkOptionParam.ITalkOptionVisualNovel => ITalkOptionVisualNovel.Pack(builder, _o.AsITalkOptionVisualNovel()).Value, 
			_ => 0, 
		};
	}
}
