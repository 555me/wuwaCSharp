using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterCompleteCondition_UnionUnion
{
	public ISpawnMonsterCompleteCondition_Union Type { get; set; }

	public object Value { get; set; }

	public ISpawnMonsterCompleteCondition_UnionUnion()
	{
		Type = ISpawnMonsterCompleteCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpawnMonsterCompleteConditionT AsISpawnMonsterCompleteCondition()
	{
		return As<ISpawnMonsterCompleteConditionT>();
	}

	public static ISpawnMonsterCompleteCondition_UnionUnion FromISpawnMonsterCompleteCondition(ISpawnMonsterCompleteConditionT _ispawnmonstercompletecondition)
	{
		return new ISpawnMonsterCompleteCondition_UnionUnion
		{
			Type = ISpawnMonsterCompleteCondition_Union.ISpawnMonsterCompleteCondition,
			Value = _ispawnmonstercompletecondition
		};
	}

	public IAllKillConditionT AsIAllKillCondition()
	{
		return As<IAllKillConditionT>();
	}

	public static ISpawnMonsterCompleteCondition_UnionUnion FromIAllKillCondition(IAllKillConditionT _iallkillcondition)
	{
		return new ISpawnMonsterCompleteCondition_UnionUnion
		{
			Type = ISpawnMonsterCompleteCondition_Union.IAllKillCondition,
			Value = _iallkillcondition
		};
	}

	public IDurationConditionT AsIDurationCondition()
	{
		return As<IDurationConditionT>();
	}

	public static ISpawnMonsterCompleteCondition_UnionUnion FromIDurationCondition(IDurationConditionT _idurationcondition)
	{
		return new ISpawnMonsterCompleteCondition_UnionUnion
		{
			Type = ISpawnMonsterCompleteCondition_Union.IDurationCondition,
			Value = _idurationcondition
		};
	}

	public IQuantityRefillConditionT AsIQuantityRefillCondition()
	{
		return As<IQuantityRefillConditionT>();
	}

	public static ISpawnMonsterCompleteCondition_UnionUnion FromIQuantityRefillCondition(IQuantityRefillConditionT _iquantityrefillcondition)
	{
		return new ISpawnMonsterCompleteCondition_UnionUnion
		{
			Type = ISpawnMonsterCompleteCondition_Union.IQuantityRefillCondition,
			Value = _iquantityrefillcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpawnMonsterCompleteCondition_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpawnMonsterCompleteCondition_Union.ISpawnMonsterCompleteCondition => ISpawnMonsterCompleteCondition.Pack(builder, _o.AsISpawnMonsterCompleteCondition()).Value, 
			ISpawnMonsterCompleteCondition_Union.IAllKillCondition => IAllKillCondition.Pack(builder, _o.AsIAllKillCondition()).Value, 
			ISpawnMonsterCompleteCondition_Union.IDurationCondition => IDurationCondition.Pack(builder, _o.AsIDurationCondition()).Value, 
			ISpawnMonsterCompleteCondition_Union.IQuantityRefillCondition => IQuantityRefillCondition.Pack(builder, _o.AsIQuantityRefillCondition()).Value, 
			_ => 0, 
		};
	}
}
