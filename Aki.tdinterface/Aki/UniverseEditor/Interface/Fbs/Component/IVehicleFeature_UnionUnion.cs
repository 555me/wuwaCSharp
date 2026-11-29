using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleFeature_UnionUnion
{
	public IVehicleFeature_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleFeature_UnionUnion()
	{
		Type = IVehicleFeature_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleFeatureT AsIVehicleFeature()
	{
		return As<IVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIVehicleFeature(IVehicleFeatureT _ivehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IVehicleFeature,
			Value = _ivehiclefeature
		};
	}

	public IMovementVehicleFeatureT AsIMovementVehicleFeature()
	{
		return As<IMovementVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIMovementVehicleFeature(IMovementVehicleFeatureT _imovementvehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IMovementVehicleFeature,
			Value = _imovementvehiclefeature
		};
	}

	public IBattleVehicleFeatureT AsIBattleVehicleFeature()
	{
		return As<IBattleVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIBattleVehicleFeature(IBattleVehicleFeatureT _ibattlevehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IBattleVehicleFeature,
			Value = _ibattlevehiclefeature
		};
	}

	public IAudioVehicleFeatureT AsIAudioVehicleFeature()
	{
		return As<IAudioVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIAudioVehicleFeature(IAudioVehicleFeatureT _iaudiovehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IAudioVehicleFeature,
			Value = _iaudiovehiclefeature
		};
	}

	public IMovablePlatformVehicleFeatureT AsIMovablePlatformVehicleFeature()
	{
		return As<IMovablePlatformVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIMovablePlatformVehicleFeature(IMovablePlatformVehicleFeatureT _imovableplatformvehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IMovablePlatformVehicleFeature,
			Value = _imovableplatformvehiclefeature
		};
	}

	public ISharingVehicleFeatureT AsISharingVehicleFeature()
	{
		return As<ISharingVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromISharingVehicleFeature(ISharingVehicleFeatureT _isharingvehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.ISharingVehicleFeature,
			Value = _isharingvehiclefeature
		};
	}

	public IPerformanceVehicleFeatureT AsIPerformanceVehicleFeature()
	{
		return As<IPerformanceVehicleFeatureT>();
	}

	public static IVehicleFeature_UnionUnion FromIPerformanceVehicleFeature(IPerformanceVehicleFeatureT _iperformancevehiclefeature)
	{
		return new IVehicleFeature_UnionUnion
		{
			Type = IVehicleFeature_Union.IPerformanceVehicleFeature,
			Value = _iperformancevehiclefeature
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleFeature_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleFeature_Union.IVehicleFeature => IVehicleFeature.Pack(builder, _o.AsIVehicleFeature()).Value, 
			IVehicleFeature_Union.IMovementVehicleFeature => IMovementVehicleFeature.Pack(builder, _o.AsIMovementVehicleFeature()).Value, 
			IVehicleFeature_Union.IBattleVehicleFeature => IBattleVehicleFeature.Pack(builder, _o.AsIBattleVehicleFeature()).Value, 
			IVehicleFeature_Union.IAudioVehicleFeature => IAudioVehicleFeature.Pack(builder, _o.AsIAudioVehicleFeature()).Value, 
			IVehicleFeature_Union.IMovablePlatformVehicleFeature => IMovablePlatformVehicleFeature.Pack(builder, _o.AsIMovablePlatformVehicleFeature()).Value, 
			IVehicleFeature_Union.ISharingVehicleFeature => ISharingVehicleFeature.Pack(builder, _o.AsISharingVehicleFeature()).Value, 
			IVehicleFeature_Union.IPerformanceVehicleFeature => IPerformanceVehicleFeature.Pack(builder, _o.AsIPerformanceVehicleFeature()).Value, 
			_ => 0, 
		};
	}
}
