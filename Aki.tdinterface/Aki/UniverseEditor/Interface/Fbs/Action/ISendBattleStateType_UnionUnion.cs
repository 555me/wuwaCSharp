using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendBattleStateType_UnionUnion
{
	public ISendBattleStateType_Union Type { get; set; }

	public object Value { get; set; }

	public ISendBattleStateType_UnionUnion()
	{
		Type = ISendBattleStateType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISendBattleStateTypeT AsISendBattleStateType()
	{
		return As<ISendBattleStateTypeT>();
	}

	public static ISendBattleStateType_UnionUnion FromISendBattleStateType(ISendBattleStateTypeT _isendbattlestatetype)
	{
		return new ISendBattleStateType_UnionUnion
		{
			Type = ISendBattleStateType_Union.ISendBattleStateType,
			Value = _isendbattlestatetype
		};
	}

	public INotifyMonsterPerceptionT AsINotifyMonsterPerception()
	{
		return As<INotifyMonsterPerceptionT>();
	}

	public static ISendBattleStateType_UnionUnion FromINotifyMonsterPerception(INotifyMonsterPerceptionT _inotifymonsterperception)
	{
		return new ISendBattleStateType_UnionUnion
		{
			Type = ISendBattleStateType_Union.INotifyMonsterPerception,
			Value = _inotifymonsterperception
		};
	}

	public ISetBattleTagT AsISetBattleTag()
	{
		return As<ISetBattleTagT>();
	}

	public static ISendBattleStateType_UnionUnion FromISetBattleTag(ISetBattleTagT _isetbattletag)
	{
		return new ISendBattleStateType_UnionUnion
		{
			Type = ISendBattleStateType_Union.ISetBattleTag,
			Value = _isetbattletag
		};
	}

	public INotifyMonsterPlayStandbyTagsT AsINotifyMonsterPlayStandbyTags()
	{
		return As<INotifyMonsterPlayStandbyTagsT>();
	}

	public static ISendBattleStateType_UnionUnion FromINotifyMonsterPlayStandbyTags(INotifyMonsterPlayStandbyTagsT _inotifymonsterplaystandbytags)
	{
		return new ISendBattleStateType_UnionUnion
		{
			Type = ISendBattleStateType_Union.INotifyMonsterPlayStandbyTags,
			Value = _inotifymonsterplaystandbytags
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISendBattleStateType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISendBattleStateType_Union.ISendBattleStateType => ISendBattleStateType.Pack(builder, _o.AsISendBattleStateType()).Value, 
			ISendBattleStateType_Union.INotifyMonsterPerception => INotifyMonsterPerception.Pack(builder, _o.AsINotifyMonsterPerception()).Value, 
			ISendBattleStateType_Union.ISetBattleTag => ISetBattleTag.Pack(builder, _o.AsISetBattleTag()).Value, 
			ISendBattleStateType_Union.INotifyMonsterPlayStandbyTags => INotifyMonsterPlayStandbyTags.Pack(builder, _o.AsINotifyMonsterPlayStandbyTags()).Value, 
			_ => 0, 
		};
	}
}
