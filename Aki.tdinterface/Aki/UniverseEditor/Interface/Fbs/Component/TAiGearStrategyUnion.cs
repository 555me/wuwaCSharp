using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAiGearStrategyUnion
{
	public TAiGearStrategy Type { get; set; }

	public object Value { get; set; }

	public TAiGearStrategyUnion()
	{
		Type = TAiGearStrategy.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRaceStrategyT AsIRaceStrategy()
	{
		return As<IRaceStrategyT>();
	}

	public static TAiGearStrategyUnion FromIRaceStrategy(IRaceStrategyT _iracestrategy)
	{
		return new TAiGearStrategyUnion
		{
			Type = TAiGearStrategy.IRaceStrategy,
			Value = _iracestrategy
		};
	}

	public IRenjuStrategyT AsIRenjuStrategy()
	{
		return As<IRenjuStrategyT>();
	}

	public static TAiGearStrategyUnion FromIRenjuStrategy(IRenjuStrategyT _irenjustrategy)
	{
		return new TAiGearStrategyUnion
		{
			Type = TAiGearStrategy.IRenjuStrategy,
			Value = _irenjustrategy
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAiGearStrategyUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAiGearStrategy.IRaceStrategy => IRaceStrategy.Pack(builder, _o.AsIRaceStrategy()).Value, 
			TAiGearStrategy.IRenjuStrategy => IRenjuStrategy.Pack(builder, _o.AsIRenjuStrategy()).Value, 
			_ => 0, 
		};
	}
}
