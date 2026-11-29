using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBattleStatePerceptionBehaviorType_UnionUnion
{
	public IBattleStatePerceptionBehaviorType_Union Type { get; set; }

	public object Value { get; set; }

	public IBattleStatePerceptionBehaviorType_UnionUnion()
	{
		Type = IBattleStatePerceptionBehaviorType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBattleStatePerceptionBehaviorTypeT AsIBattleStatePerceptionBehaviorType()
	{
		return As<IBattleStatePerceptionBehaviorTypeT>();
	}

	public static IBattleStatePerceptionBehaviorType_UnionUnion FromIBattleStatePerceptionBehaviorType(IBattleStatePerceptionBehaviorTypeT _ibattlestateperceptionbehaviortype)
	{
		return new IBattleStatePerceptionBehaviorType_UnionUnion
		{
			Type = IBattleStatePerceptionBehaviorType_Union.IBattleStatePerceptionBehaviorType,
			Value = _ibattlestateperceptionbehaviortype
		};
	}

	public IPerceptionNotifyGatherToEntityT AsIPerceptionNotifyGatherToEntity()
	{
		return As<IPerceptionNotifyGatherToEntityT>();
	}

	public static IBattleStatePerceptionBehaviorType_UnionUnion FromIPerceptionNotifyGatherToEntity(IPerceptionNotifyGatherToEntityT _iperceptionnotifygathertoentity)
	{
		return new IBattleStatePerceptionBehaviorType_UnionUnion
		{
			Type = IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToEntity,
			Value = _iperceptionnotifygathertoentity
		};
	}

	public IPerceptionNotifyGatherToPlayerT AsIPerceptionNotifyGatherToPlayer()
	{
		return As<IPerceptionNotifyGatherToPlayerT>();
	}

	public static IBattleStatePerceptionBehaviorType_UnionUnion FromIPerceptionNotifyGatherToPlayer(IPerceptionNotifyGatherToPlayerT _iperceptionnotifygathertoplayer)
	{
		return new IBattleStatePerceptionBehaviorType_UnionUnion
		{
			Type = IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToPlayer,
			Value = _iperceptionnotifygathertoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBattleStatePerceptionBehaviorType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBattleStatePerceptionBehaviorType_Union.IBattleStatePerceptionBehaviorType => IBattleStatePerceptionBehaviorType.Pack(builder, _o.AsIBattleStatePerceptionBehaviorType()).Value, 
			IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToEntity => IPerceptionNotifyGatherToEntity.Pack(builder, _o.AsIPerceptionNotifyGatherToEntity()).Value, 
			IBattleStatePerceptionBehaviorType_Union.IPerceptionNotifyGatherToPlayer => IPerceptionNotifyGatherToPlayer.Pack(builder, _o.AsIPerceptionNotifyGatherToPlayer()).Value, 
			_ => 0, 
		};
	}
}
