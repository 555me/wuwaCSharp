using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TStateOptionUnion
{
	public TStateOption Type { get; set; }

	public object Value { get; set; }

	public TStateOptionUnion()
	{
		Type = TStateOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INotifyMonsterPerceptionT AsINotifyMonsterPerception()
	{
		return As<INotifyMonsterPerceptionT>();
	}

	public static TStateOptionUnion FromINotifyMonsterPerception(INotifyMonsterPerceptionT _inotifymonsterperception)
	{
		return new TStateOptionUnion
		{
			Type = TStateOption.INotifyMonsterPerception,
			Value = _inotifymonsterperception
		};
	}

	public INotifyMonsterPlayStandbyTagsT AsINotifyMonsterPlayStandbyTags()
	{
		return As<INotifyMonsterPlayStandbyTagsT>();
	}

	public static TStateOptionUnion FromINotifyMonsterPlayStandbyTags(INotifyMonsterPlayStandbyTagsT _inotifymonsterplaystandbytags)
	{
		return new TStateOptionUnion
		{
			Type = TStateOption.INotifyMonsterPlayStandbyTags,
			Value = _inotifymonsterplaystandbytags
		};
	}

	public ISetBattleTagT AsISetBattleTag()
	{
		return As<ISetBattleTagT>();
	}

	public static TStateOptionUnion FromISetBattleTag(ISetBattleTagT _isetbattletag)
	{
		return new TStateOptionUnion
		{
			Type = TStateOption.ISetBattleTag,
			Value = _isetbattletag
		};
	}

	public static int Pack(FlatBufferBuilder builder, TStateOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TStateOption.INotifyMonsterPerception => INotifyMonsterPerception.Pack(builder, _o.AsINotifyMonsterPerception()).Value, 
			TStateOption.INotifyMonsterPlayStandbyTags => INotifyMonsterPlayStandbyTags.Pack(builder, _o.AsINotifyMonsterPlayStandbyTags()).Value, 
			TStateOption.ISetBattleTag => ISetBattleTag.Pack(builder, _o.AsISetBattleTag()).Value, 
			_ => 0, 
		};
	}
}
