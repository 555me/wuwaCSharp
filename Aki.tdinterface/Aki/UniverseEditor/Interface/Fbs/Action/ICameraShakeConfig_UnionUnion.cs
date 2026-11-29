using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraShakeConfig_UnionUnion
{
	public ICameraShakeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ICameraShakeConfig_UnionUnion()
	{
		Type = ICameraShakeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICameraShakeConfigT AsICameraShakeConfig()
	{
		return As<ICameraShakeConfigT>();
	}

	public static ICameraShakeConfig_UnionUnion FromICameraShakeConfig(ICameraShakeConfigT _icamerashakeconfig)
	{
		return new ICameraShakeConfig_UnionUnion
		{
			Type = ICameraShakeConfig_Union.ICameraShakeConfig,
			Value = _icamerashakeconfig
		};
	}

	public IConstantCameraShakeT AsIConstantCameraShake()
	{
		return As<IConstantCameraShakeT>();
	}

	public static ICameraShakeConfig_UnionUnion FromIConstantCameraShake(IConstantCameraShakeT _iconstantcamerashake)
	{
		return new ICameraShakeConfig_UnionUnion
		{
			Type = ICameraShakeConfig_Union.IConstantCameraShake,
			Value = _iconstantcamerashake
		};
	}

	public ILinearOverRangeCameraShakeT AsILinearOverRangeCameraShake()
	{
		return As<ILinearOverRangeCameraShakeT>();
	}

	public static ICameraShakeConfig_UnionUnion FromILinearOverRangeCameraShake(ILinearOverRangeCameraShakeT _ilinearoverrangecamerashake)
	{
		return new ICameraShakeConfig_UnionUnion
		{
			Type = ICameraShakeConfig_Union.ILinearOverRangeCameraShake,
			Value = _ilinearoverrangecamerashake
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICameraShakeConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICameraShakeConfig_Union.ICameraShakeConfig => ICameraShakeConfig.Pack(builder, _o.AsICameraShakeConfig()).Value, 
			ICameraShakeConfig_Union.IConstantCameraShake => IConstantCameraShake.Pack(builder, _o.AsIConstantCameraShake()).Value, 
			ICameraShakeConfig_Union.ILinearOverRangeCameraShake => ILinearOverRangeCameraShake.Pack(builder, _o.AsILinearOverRangeCameraShake()).Value, 
			_ => 0, 
		};
	}
}
