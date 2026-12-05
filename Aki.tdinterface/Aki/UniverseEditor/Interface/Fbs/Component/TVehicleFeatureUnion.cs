using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TVehicleFeatureUnion
{
	public TVehicleFeature Type { get; set; }

	public object Value { get; set; }

	public TVehicleFeatureUnion()
	{
		Type = TVehicleFeature.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAudioVehicleFeatureT AsIAudioVehicleFeature()
	{
		return As<IAudioVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromIAudioVehicleFeature(IAudioVehicleFeatureT _iaudiovehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.IAudioVehicleFeature,
			Value = _iaudiovehiclefeature
		};
	}

	public IBattleVehicleFeatureT AsIBattleVehicleFeature()
	{
		return As<IBattleVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromIBattleVehicleFeature(IBattleVehicleFeatureT _ibattlevehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.IBattleVehicleFeature,
			Value = _ibattlevehiclefeature
		};
	}

	public IMovablePlatformVehicleFeatureT AsIMovablePlatformVehicleFeature()
	{
		return As<IMovablePlatformVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromIMovablePlatformVehicleFeature(IMovablePlatformVehicleFeatureT _imovableplatformvehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.IMovablePlatformVehicleFeature,
			Value = _imovableplatformvehiclefeature
		};
	}

	public IMovementVehicleFeatureT AsIMovementVehicleFeature()
	{
		return As<IMovementVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromIMovementVehicleFeature(IMovementVehicleFeatureT _imovementvehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.IMovementVehicleFeature,
			Value = _imovementvehiclefeature
		};
	}

	public IPerformanceVehicleFeatureT AsIPerformanceVehicleFeature()
	{
		return As<IPerformanceVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromIPerformanceVehicleFeature(IPerformanceVehicleFeatureT _iperformancevehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.IPerformanceVehicleFeature,
			Value = _iperformancevehiclefeature
		};
	}

	public ISharingVehicleFeatureT AsISharingVehicleFeature()
	{
		return As<ISharingVehicleFeatureT>();
	}

	public static TVehicleFeatureUnion FromISharingVehicleFeature(ISharingVehicleFeatureT _isharingvehiclefeature)
	{
		return new TVehicleFeatureUnion
		{
			Type = TVehicleFeature.ISharingVehicleFeature,
			Value = _isharingvehiclefeature
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleFeatureUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleFeature.IAudioVehicleFeature => IAudioVehicleFeature.Pack(builder, _o.AsIAudioVehicleFeature()).Value, 
			TVehicleFeature.IBattleVehicleFeature => IBattleVehicleFeature.Pack(builder, _o.AsIBattleVehicleFeature()).Value, 
			TVehicleFeature.IMovablePlatformVehicleFeature => IMovablePlatformVehicleFeature.Pack(builder, _o.AsIMovablePlatformVehicleFeature()).Value, 
			TVehicleFeature.IMovementVehicleFeature => IMovementVehicleFeature.Pack(builder, _o.AsIMovementVehicleFeature()).Value, 
			TVehicleFeature.IPerformanceVehicleFeature => IPerformanceVehicleFeature.Pack(builder, _o.AsIPerformanceVehicleFeature()).Value, 
			TVehicleFeature.ISharingVehicleFeature => ISharingVehicleFeature.Pack(builder, _o.AsISharingVehicleFeature()).Value, 
			_ => 0, 
		};
	}
}
