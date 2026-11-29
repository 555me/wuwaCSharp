using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTrapDefensePlayerOperationTypeUnion
{
	public TTrapDefensePlayerOperationType Type { get; set; }

	public object Value { get; set; }

	public TTrapDefensePlayerOperationTypeUnion()
	{
		Type = TTrapDefensePlayerOperationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefensePlayerOperationConstructTrapT AsITrapDefensePlayerOperationConstructTrap()
	{
		return As<ITrapDefensePlayerOperationConstructTrapT>();
	}

	public static TTrapDefensePlayerOperationTypeUnion FromITrapDefensePlayerOperationConstructTrap(ITrapDefensePlayerOperationConstructTrapT _itrapdefenseplayeroperationconstructtrap)
	{
		return new TTrapDefensePlayerOperationTypeUnion
		{
			Type = TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationConstructTrap,
			Value = _itrapdefenseplayeroperationconstructtrap
		};
	}

	public ITrapDefensePlayerOperationRecycleTrapT AsITrapDefensePlayerOperationRecycleTrap()
	{
		return As<ITrapDefensePlayerOperationRecycleTrapT>();
	}

	public static TTrapDefensePlayerOperationTypeUnion FromITrapDefensePlayerOperationRecycleTrap(ITrapDefensePlayerOperationRecycleTrapT _itrapdefenseplayeroperationrecycletrap)
	{
		return new TTrapDefensePlayerOperationTypeUnion
		{
			Type = TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationRecycleTrap,
			Value = _itrapdefenseplayeroperationrecycletrap
		};
	}

	public ITrapDefensePlayerOperationSpawnMonsterT AsITrapDefensePlayerOperationSpawnMonster()
	{
		return As<ITrapDefensePlayerOperationSpawnMonsterT>();
	}

	public static TTrapDefensePlayerOperationTypeUnion FromITrapDefensePlayerOperationSpawnMonster(ITrapDefensePlayerOperationSpawnMonsterT _itrapdefenseplayeroperationspawnmonster)
	{
		return new TTrapDefensePlayerOperationTypeUnion
		{
			Type = TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationSpawnMonster,
			Value = _itrapdefenseplayeroperationspawnmonster
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrapDefensePlayerOperationTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationConstructTrap => ITrapDefensePlayerOperationConstructTrap.Pack(builder, _o.AsITrapDefensePlayerOperationConstructTrap()).Value, 
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationRecycleTrap => ITrapDefensePlayerOperationRecycleTrap.Pack(builder, _o.AsITrapDefensePlayerOperationRecycleTrap()).Value, 
			TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationSpawnMonster => ITrapDefensePlayerOperationSpawnMonster.Pack(builder, _o.AsITrapDefensePlayerOperationSpawnMonster()).Value, 
			_ => 0, 
		};
	}
}
