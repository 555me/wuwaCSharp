using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrapDefensePlayerOperationType_UnionUnion
{
	public ITrapDefensePlayerOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public ITrapDefensePlayerOperationType_UnionUnion()
	{
		Type = ITrapDefensePlayerOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefensePlayerOperationTypeT AsITrapDefensePlayerOperationType()
	{
		return As<ITrapDefensePlayerOperationTypeT>();
	}

	public static ITrapDefensePlayerOperationType_UnionUnion FromITrapDefensePlayerOperationType(ITrapDefensePlayerOperationTypeT _itrapdefenseplayeroperationtype)
	{
		return new ITrapDefensePlayerOperationType_UnionUnion
		{
			Type = ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationType,
			Value = _itrapdefenseplayeroperationtype
		};
	}

	public ITrapDefensePlayerOperationRecycleTrapT AsITrapDefensePlayerOperationRecycleTrap()
	{
		return As<ITrapDefensePlayerOperationRecycleTrapT>();
	}

	public static ITrapDefensePlayerOperationType_UnionUnion FromITrapDefensePlayerOperationRecycleTrap(ITrapDefensePlayerOperationRecycleTrapT _itrapdefenseplayeroperationrecycletrap)
	{
		return new ITrapDefensePlayerOperationType_UnionUnion
		{
			Type = ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationRecycleTrap,
			Value = _itrapdefenseplayeroperationrecycletrap
		};
	}

	public ITrapDefensePlayerOperationConstructTrapT AsITrapDefensePlayerOperationConstructTrap()
	{
		return As<ITrapDefensePlayerOperationConstructTrapT>();
	}

	public static ITrapDefensePlayerOperationType_UnionUnion FromITrapDefensePlayerOperationConstructTrap(ITrapDefensePlayerOperationConstructTrapT _itrapdefenseplayeroperationconstructtrap)
	{
		return new ITrapDefensePlayerOperationType_UnionUnion
		{
			Type = ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationConstructTrap,
			Value = _itrapdefenseplayeroperationconstructtrap
		};
	}

	public ITrapDefensePlayerOperationSpawnMonsterT AsITrapDefensePlayerOperationSpawnMonster()
	{
		return As<ITrapDefensePlayerOperationSpawnMonsterT>();
	}

	public static ITrapDefensePlayerOperationType_UnionUnion FromITrapDefensePlayerOperationSpawnMonster(ITrapDefensePlayerOperationSpawnMonsterT _itrapdefenseplayeroperationspawnmonster)
	{
		return new ITrapDefensePlayerOperationType_UnionUnion
		{
			Type = ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationSpawnMonster,
			Value = _itrapdefenseplayeroperationspawnmonster
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrapDefensePlayerOperationType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationType => ITrapDefensePlayerOperationType.Pack(builder, _o.AsITrapDefensePlayerOperationType()).Value, 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationRecycleTrap => ITrapDefensePlayerOperationRecycleTrap.Pack(builder, _o.AsITrapDefensePlayerOperationRecycleTrap()).Value, 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationConstructTrap => ITrapDefensePlayerOperationConstructTrap.Pack(builder, _o.AsITrapDefensePlayerOperationConstructTrap()).Value, 
			ITrapDefensePlayerOperationType_Union.ITrapDefensePlayerOperationSpawnMonster => ITrapDefensePlayerOperationSpawnMonster.Pack(builder, _o.AsITrapDefensePlayerOperationSpawnMonster()).Value, 
			_ => 0, 
		};
	}
}
