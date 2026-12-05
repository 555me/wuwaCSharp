using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionParamType_UnionUnion
{
	public ITalkOptionParamType_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkOptionParamType_UnionUnion()
	{
		Type = ITalkOptionParamType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkOptionParamTypeT AsITalkOptionParamType()
	{
		return As<ITalkOptionParamTypeT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionParamType(ITalkOptionParamTypeT _italkoptionparamtype)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionParamType,
			Value = _italkoptionparamtype
		};
	}

	public ITalkOptionQteSucceedT AsITalkOptionQteSucceed()
	{
		return As<ITalkOptionQteSucceedT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionQteSucceed(ITalkOptionQteSucceedT _italkoptionqtesucceed)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionQteSucceed,
			Value = _italkoptionqtesucceed
		};
	}

	public ITalkOptionQteFailedT AsITalkOptionQteFailed()
	{
		return As<ITalkOptionQteFailedT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionQteFailed(ITalkOptionQteFailedT _italkoptionqtefailed)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionQteFailed,
			Value = _italkoptionqtefailed
		};
	}

	public ITalkOptionQteSucceedDelayExecT AsITalkOptionQteSucceedDelayExec()
	{
		return As<ITalkOptionQteSucceedDelayExecT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionQteSucceedDelayExec(ITalkOptionQteSucceedDelayExecT _italkoptionqtesucceeddelayexec)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionQteSucceedDelayExec,
			Value = _italkoptionqtesucceeddelayexec
		};
	}

	public ITalkOptionQteFailedDelayExecT AsITalkOptionQteFailedDelayExec()
	{
		return As<ITalkOptionQteFailedDelayExecT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionQteFailedDelayExec(ITalkOptionQteFailedDelayExecT _italkoptionqtefaileddelayexec)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionQteFailedDelayExec,
			Value = _italkoptionqtefaileddelayexec
		};
	}

	public ITalkOptionRogueRandomEventT AsITalkOptionRogueRandomEvent()
	{
		return As<ITalkOptionRogueRandomEventT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionRogueRandomEvent(ITalkOptionRogueRandomEventT _italkoptionroguerandomevent)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionRogueRandomEvent,
			Value = _italkoptionroguerandomevent
		};
	}

	public ITalkOptionPhoneMessageEmojiT AsITalkOptionPhoneMessageEmoji()
	{
		return As<ITalkOptionPhoneMessageEmojiT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionPhoneMessageEmoji(ITalkOptionPhoneMessageEmojiT _italkoptionphonemessageemoji)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionPhoneMessageEmoji,
			Value = _italkoptionphonemessageemoji
		};
	}

	public ITalkOptionVisualNovelT AsITalkOptionVisualNovel()
	{
		return As<ITalkOptionVisualNovelT>();
	}

	public static ITalkOptionParamType_UnionUnion FromITalkOptionVisualNovel(ITalkOptionVisualNovelT _italkoptionvisualnovel)
	{
		return new ITalkOptionParamType_UnionUnion
		{
			Type = ITalkOptionParamType_Union.ITalkOptionVisualNovel,
			Value = _italkoptionvisualnovel
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkOptionParamType_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkOptionParamType_Union.ITalkOptionParamType => ITalkOptionParamType.Pack(builder, _o.AsITalkOptionParamType()).Value, 
			ITalkOptionParamType_Union.ITalkOptionQteSucceed => ITalkOptionQteSucceed.Pack(builder, _o.AsITalkOptionQteSucceed()).Value, 
			ITalkOptionParamType_Union.ITalkOptionQteFailed => ITalkOptionQteFailed.Pack(builder, _o.AsITalkOptionQteFailed()).Value, 
			ITalkOptionParamType_Union.ITalkOptionQteSucceedDelayExec => ITalkOptionQteSucceedDelayExec.Pack(builder, _o.AsITalkOptionQteSucceedDelayExec()).Value, 
			ITalkOptionParamType_Union.ITalkOptionQteFailedDelayExec => ITalkOptionQteFailedDelayExec.Pack(builder, _o.AsITalkOptionQteFailedDelayExec()).Value, 
			ITalkOptionParamType_Union.ITalkOptionRogueRandomEvent => ITalkOptionRogueRandomEvent.Pack(builder, _o.AsITalkOptionRogueRandomEvent()).Value, 
			ITalkOptionParamType_Union.ITalkOptionPhoneMessageEmoji => ITalkOptionPhoneMessageEmoji.Pack(builder, _o.AsITalkOptionPhoneMessageEmoji()).Value, 
			ITalkOptionParamType_Union.ITalkOptionVisualNovel => ITalkOptionVisualNovel.Pack(builder, _o.AsITalkOptionVisualNovel()).Value, 
			_ => 0, 
		};
	}
}
