using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTeleControlConfig_UnionUnion
{
	public ISetTeleControlConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISetTeleControlConfig_UnionUnion()
	{
		Type = ISetTeleControlConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetTeleControlConfigT AsISetTeleControlConfig()
	{
		return As<ISetTeleControlConfigT>();
	}

	public static ISetTeleControlConfig_UnionUnion FromISetTeleControlConfig(ISetTeleControlConfigT _isettelecontrolconfig)
	{
		return new ISetTeleControlConfig_UnionUnion
		{
			Type = ISetTeleControlConfig_Union.ISetTeleControlConfig,
			Value = _isettelecontrolconfig
		};
	}

	public IOpenGravityT AsIOpenGravity()
	{
		return As<IOpenGravityT>();
	}

	public static ISetTeleControlConfig_UnionUnion FromIOpenGravity(IOpenGravityT _iopengravity)
	{
		return new ISetTeleControlConfig_UnionUnion
		{
			Type = ISetTeleControlConfig_Union.IOpenGravity,
			Value = _iopengravity
		};
	}

	public ISetResetPositionT AsISetResetPosition()
	{
		return As<ISetResetPositionT>();
	}

	public static ISetTeleControlConfig_UnionUnion FromISetResetPosition(ISetResetPositionT _isetresetposition)
	{
		return new ISetTeleControlConfig_UnionUnion
		{
			Type = ISetTeleControlConfig_Union.ISetResetPosition,
			Value = _isetresetposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetTeleControlConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetTeleControlConfig_Union.ISetTeleControlConfig => ISetTeleControlConfig.Pack(builder, _o.AsISetTeleControlConfig()).Value, 
			ISetTeleControlConfig_Union.IOpenGravity => IOpenGravity.Pack(builder, _o.AsIOpenGravity()).Value, 
			ISetTeleControlConfig_Union.ISetResetPosition => ISetResetPosition.Pack(builder, _o.AsISetResetPosition()).Value, 
			_ => 0, 
		};
	}
}
