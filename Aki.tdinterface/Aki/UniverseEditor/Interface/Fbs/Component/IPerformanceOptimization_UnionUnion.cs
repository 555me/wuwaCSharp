using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPerformanceOptimization_UnionUnion
{
	public IPerformanceOptimization_Union Type { get; set; }

	public object Value { get; set; }

	public IPerformanceOptimization_UnionUnion()
	{
		Type = IPerformanceOptimization_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPerformanceOptimizationT AsIPerformanceOptimization()
	{
		return As<IPerformanceOptimizationT>();
	}

	public static IPerformanceOptimization_UnionUnion FromIPerformanceOptimization(IPerformanceOptimizationT _iperformanceoptimization)
	{
		return new IPerformanceOptimization_UnionUnion
		{
			Type = IPerformanceOptimization_Union.IPerformanceOptimization,
			Value = _iperformanceoptimization
		};
	}

	public IPlaneMovementOptimizationConfigT AsIPlaneMovementOptimizationConfig()
	{
		return As<IPlaneMovementOptimizationConfigT>();
	}

	public static IPerformanceOptimization_UnionUnion FromIPlaneMovementOptimizationConfig(IPlaneMovementOptimizationConfigT _iplanemovementoptimizationconfig)
	{
		return new IPerformanceOptimization_UnionUnion
		{
			Type = IPerformanceOptimization_Union.IPlaneMovementOptimizationConfig,
			Value = _iplanemovementoptimizationconfig
		};
	}

	public IDamageTextOptimizationConfigT AsIDamageTextOptimizationConfig()
	{
		return As<IDamageTextOptimizationConfigT>();
	}

	public static IPerformanceOptimization_UnionUnion FromIDamageTextOptimizationConfig(IDamageTextOptimizationConfigT _idamagetextoptimizationconfig)
	{
		return new IPerformanceOptimization_UnionUnion
		{
			Type = IPerformanceOptimization_Union.IDamageTextOptimizationConfig,
			Value = _idamagetextoptimizationconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPerformanceOptimization_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPerformanceOptimization_Union.IPerformanceOptimization => IPerformanceOptimization.Pack(builder, _o.AsIPerformanceOptimization()).Value, 
			IPerformanceOptimization_Union.IPlaneMovementOptimizationConfig => IPlaneMovementOptimizationConfig.Pack(builder, _o.AsIPlaneMovementOptimizationConfig()).Value, 
			IPerformanceOptimization_Union.IDamageTextOptimizationConfig => IDamageTextOptimizationConfig.Pack(builder, _o.AsIDamageTextOptimizationConfig()).Value, 
			_ => 0, 
		};
	}
}
