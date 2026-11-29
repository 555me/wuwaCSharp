using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAiGearStrategy_UnionUnion
{
	public IAiGearStrategy_Union Type { get; set; }

	public object Value { get; set; }

	public IAiGearStrategy_UnionUnion()
	{
		Type = IAiGearStrategy_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAiGearStrategyT AsIAiGearStrategy()
	{
		return As<IAiGearStrategyT>();
	}

	public static IAiGearStrategy_UnionUnion FromIAiGearStrategy(IAiGearStrategyT _iaigearstrategy)
	{
		return new IAiGearStrategy_UnionUnion
		{
			Type = IAiGearStrategy_Union.IAiGearStrategy,
			Value = _iaigearstrategy
		};
	}

	public IRenjuStrategyT AsIRenjuStrategy()
	{
		return As<IRenjuStrategyT>();
	}

	public static IAiGearStrategy_UnionUnion FromIRenjuStrategy(IRenjuStrategyT _irenjustrategy)
	{
		return new IAiGearStrategy_UnionUnion
		{
			Type = IAiGearStrategy_Union.IRenjuStrategy,
			Value = _irenjustrategy
		};
	}

	public IRaceStrategyT AsIRaceStrategy()
	{
		return As<IRaceStrategyT>();
	}

	public static IAiGearStrategy_UnionUnion FromIRaceStrategy(IRaceStrategyT _iracestrategy)
	{
		return new IAiGearStrategy_UnionUnion
		{
			Type = IAiGearStrategy_Union.IRaceStrategy,
			Value = _iracestrategy
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAiGearStrategy_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAiGearStrategy_Union.IAiGearStrategy => IAiGearStrategy.Pack(builder, _o.AsIAiGearStrategy()).Value, 
			IAiGearStrategy_Union.IRenjuStrategy => IRenjuStrategy.Pack(builder, _o.AsIRenjuStrategy()).Value, 
			IAiGearStrategy_Union.IRaceStrategy => IRaceStrategy.Pack(builder, _o.AsIRaceStrategy()).Value, 
			_ => 0, 
		};
	}
}
