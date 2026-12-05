using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICurveControlConfig_UnionUnion
{
	public ICurveControlConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ICurveControlConfig_UnionUnion()
	{
		Type = ICurveControlConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICurveControlConfigT AsICurveControlConfig()
	{
		return As<ICurveControlConfigT>();
	}

	public static ICurveControlConfig_UnionUnion FromICurveControlConfig(ICurveControlConfigT _icurvecontrolconfig)
	{
		return new ICurveControlConfig_UnionUnion
		{
			Type = ICurveControlConfig_Union.ICurveControlConfig,
			Value = _icurvecontrolconfig
		};
	}

	public IChargeSlashControlT AsIChargeSlashControl()
	{
		return As<IChargeSlashControlT>();
	}

	public static ICurveControlConfig_UnionUnion FromIChargeSlashControl(IChargeSlashControlT _ichargeslashcontrol)
	{
		return new ICurveControlConfig_UnionUnion
		{
			Type = ICurveControlConfig_Union.IChargeSlashControl,
			Value = _ichargeslashcontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICurveControlConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICurveControlConfig_Union.ICurveControlConfig => ICurveControlConfig.Pack(builder, _o.AsICurveControlConfig()).Value, 
			ICurveControlConfig_Union.IChargeSlashControl => IChargeSlashControl.Pack(builder, _o.AsIChargeSlashControl()).Value, 
			_ => 0, 
		};
	}
}
