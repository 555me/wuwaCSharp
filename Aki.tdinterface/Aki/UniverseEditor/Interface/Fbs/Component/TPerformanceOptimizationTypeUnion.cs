using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPerformanceOptimizationTypeUnion
{
	public TPerformanceOptimizationType Type { get; set; }

	public object Value { get; set; }

	public TPerformanceOptimizationTypeUnion()
	{
		Type = TPerformanceOptimizationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDamageTextOptimizationConfigT AsIDamageTextOptimizationConfig()
	{
		return As<IDamageTextOptimizationConfigT>();
	}

	public static TPerformanceOptimizationTypeUnion FromIDamageTextOptimizationConfig(IDamageTextOptimizationConfigT _idamagetextoptimizationconfig)
	{
		return new TPerformanceOptimizationTypeUnion
		{
			Type = TPerformanceOptimizationType.IDamageTextOptimizationConfig,
			Value = _idamagetextoptimizationconfig
		};
	}

	public IPlaneMovementOptimizationConfigT AsIPlaneMovementOptimizationConfig()
	{
		return As<IPlaneMovementOptimizationConfigT>();
	}

	public static TPerformanceOptimizationTypeUnion FromIPlaneMovementOptimizationConfig(IPlaneMovementOptimizationConfigT _iplanemovementoptimizationconfig)
	{
		return new TPerformanceOptimizationTypeUnion
		{
			Type = TPerformanceOptimizationType.IPlaneMovementOptimizationConfig,
			Value = _iplanemovementoptimizationconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPerformanceOptimizationTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPerformanceOptimizationType.IDamageTextOptimizationConfig => IDamageTextOptimizationConfig.Pack(builder, _o.AsIDamageTextOptimizationConfig()).Value, 
			TPerformanceOptimizationType.IPlaneMovementOptimizationConfig => IPlaneMovementOptimizationConfig.Pack(builder, _o.AsIPlaneMovementOptimizationConfig()).Value, 
			_ => 0, 
		};
	}
}
