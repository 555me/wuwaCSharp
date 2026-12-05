using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTrapDefenseEventBase_UnionUnion
{
	public ICheckTrapDefenseEventBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckTrapDefenseEventBase_UnionUnion()
	{
		Type = ICheckTrapDefenseEventBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckTrapDefenseEventBaseT AsICheckTrapDefenseEventBase()
	{
		return As<ICheckTrapDefenseEventBaseT>();
	}

	public static ICheckTrapDefenseEventBase_UnionUnion FromICheckTrapDefenseEventBase(ICheckTrapDefenseEventBaseT _ichecktrapdefenseeventbase)
	{
		return new ICheckTrapDefenseEventBase_UnionUnion
		{
			Type = ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventBase,
			Value = _ichecktrapdefenseeventbase
		};
	}

	public ICheckTrapDefenseEventMonsterKilledT AsICheckTrapDefenseEventMonsterKilled()
	{
		return As<ICheckTrapDefenseEventMonsterKilledT>();
	}

	public static ICheckTrapDefenseEventBase_UnionUnion FromICheckTrapDefenseEventMonsterKilled(ICheckTrapDefenseEventMonsterKilledT _ichecktrapdefenseeventmonsterkilled)
	{
		return new ICheckTrapDefenseEventBase_UnionUnion
		{
			Type = ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventMonsterKilled,
			Value = _ichecktrapdefenseeventmonsterkilled
		};
	}

	public ICheckTrapDefenseBdBuffQualityUpT AsICheckTrapDefenseBdBuffQualityUp()
	{
		return As<ICheckTrapDefenseBdBuffQualityUpT>();
	}

	public static ICheckTrapDefenseEventBase_UnionUnion FromICheckTrapDefenseBdBuffQualityUp(ICheckTrapDefenseBdBuffQualityUpT _ichecktrapdefensebdbuffqualityup)
	{
		return new ICheckTrapDefenseEventBase_UnionUnion
		{
			Type = ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseBdBuffQualityUp,
			Value = _ichecktrapdefensebdbuffqualityup
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckTrapDefenseEventBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventBase => ICheckTrapDefenseEventBase.Pack(builder, _o.AsICheckTrapDefenseEventBase()).Value, 
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseEventMonsterKilled => ICheckTrapDefenseEventMonsterKilled.Pack(builder, _o.AsICheckTrapDefenseEventMonsterKilled()).Value, 
			ICheckTrapDefenseEventBase_Union.ICheckTrapDefenseBdBuffQualityUp => ICheckTrapDefenseBdBuffQualityUp.Pack(builder, _o.AsICheckTrapDefenseBdBuffQualityUp()).Value, 
			_ => 0, 
		};
	}
}
