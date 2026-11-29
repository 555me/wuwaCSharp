using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCameraShakeConfigUnion
{
	public TCameraShakeConfig Type { get; set; }

	public object Value { get; set; }

	public TCameraShakeConfigUnion()
	{
		Type = TCameraShakeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConstantCameraShakeT AsIConstantCameraShake()
	{
		return As<IConstantCameraShakeT>();
	}

	public static TCameraShakeConfigUnion FromIConstantCameraShake(IConstantCameraShakeT _iconstantcamerashake)
	{
		return new TCameraShakeConfigUnion
		{
			Type = TCameraShakeConfig.IConstantCameraShake,
			Value = _iconstantcamerashake
		};
	}

	public ILinearOverRangeCameraShakeT AsILinearOverRangeCameraShake()
	{
		return As<ILinearOverRangeCameraShakeT>();
	}

	public static TCameraShakeConfigUnion FromILinearOverRangeCameraShake(ILinearOverRangeCameraShakeT _ilinearoverrangecamerashake)
	{
		return new TCameraShakeConfigUnion
		{
			Type = TCameraShakeConfig.ILinearOverRangeCameraShake,
			Value = _ilinearoverrangecamerashake
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCameraShakeConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCameraShakeConfig.IConstantCameraShake => IConstantCameraShake.Pack(builder, _o.AsIConstantCameraShake()).Value, 
			TCameraShakeConfig.ILinearOverRangeCameraShake => ILinearOverRangeCameraShake.Pack(builder, _o.AsILinearOverRangeCameraShake()).Value, 
			_ => 0, 
		};
	}
}
