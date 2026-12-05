using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TBattleStatePerceptionBehaviorUnion
{
	public TBattleStatePerceptionBehavior Type { get; set; }

	public object Value { get; set; }

	public TBattleStatePerceptionBehaviorUnion()
	{
		Type = TBattleStatePerceptionBehavior.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerceptionNotifyGatherToEntityT AsIPerceptionNotifyGatherToEntity()
	{
		return As<IPerceptionNotifyGatherToEntityT>();
	}

	public static TBattleStatePerceptionBehaviorUnion FromIPerceptionNotifyGatherToEntity(IPerceptionNotifyGatherToEntityT _iperceptionnotifygathertoentity)
	{
		return new TBattleStatePerceptionBehaviorUnion
		{
			Type = TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToEntity,
			Value = _iperceptionnotifygathertoentity
		};
	}

	public IPerceptionNotifyGatherToPlayerT AsIPerceptionNotifyGatherToPlayer()
	{
		return As<IPerceptionNotifyGatherToPlayerT>();
	}

	public static TBattleStatePerceptionBehaviorUnion FromIPerceptionNotifyGatherToPlayer(IPerceptionNotifyGatherToPlayerT _iperceptionnotifygathertoplayer)
	{
		return new TBattleStatePerceptionBehaviorUnion
		{
			Type = TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToPlayer,
			Value = _iperceptionnotifygathertoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBattleStatePerceptionBehaviorUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToEntity => IPerceptionNotifyGatherToEntity.Pack(builder, _o.AsIPerceptionNotifyGatherToEntity()).Value, 
			TBattleStatePerceptionBehavior.IPerceptionNotifyGatherToPlayer => IPerceptionNotifyGatherToPlayer.Pack(builder, _o.AsIPerceptionNotifyGatherToPlayer()).Value, 
			_ => 0, 
		};
	}
}
