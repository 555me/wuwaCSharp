using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableControlType_UnionUnion
{
	public ITurntableControlType_Union Type { get; set; }

	public object Value { get; set; }

	public ITurntableControlType_UnionUnion()
	{
		Type = ITurntableControlType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITurntableControlTypeT AsITurntableControlType()
	{
		return As<ITurntableControlTypeT>();
	}

	public static ITurntableControlType_UnionUnion FromITurntableControlType(ITurntableControlTypeT _iturntablecontroltype)
	{
		return new ITurntableControlType_UnionUnion
		{
			Type = ITurntableControlType_Union.ITurntableControlType,
			Value = _iturntablecontroltype
		};
	}

	public IFreeAngleTurntableT AsIFreeAngleTurntable()
	{
		return As<IFreeAngleTurntableT>();
	}

	public static ITurntableControlType_UnionUnion FromIFreeAngleTurntable(IFreeAngleTurntableT _ifreeangleturntable)
	{
		return new ITurntableControlType_UnionUnion
		{
			Type = ITurntableControlType_Union.IFreeAngleTurntable,
			Value = _ifreeangleturntable
		};
	}

	public IFixedAngleTurntableT AsIFixedAngleTurntable()
	{
		return As<IFixedAngleTurntableT>();
	}

	public static ITurntableControlType_UnionUnion FromIFixedAngleTurntable(IFixedAngleTurntableT _ifixedangleturntable)
	{
		return new ITurntableControlType_UnionUnion
		{
			Type = ITurntableControlType_Union.IFixedAngleTurntable,
			Value = _ifixedangleturntable
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITurntableControlType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITurntableControlType_Union.ITurntableControlType => ITurntableControlType.Pack(builder, _o.AsITurntableControlType()).Value, 
			ITurntableControlType_Union.IFreeAngleTurntable => IFreeAngleTurntable.Pack(builder, _o.AsIFreeAngleTurntable()).Value, 
			ITurntableControlType_Union.IFixedAngleTurntable => IFixedAngleTurntable.Pack(builder, _o.AsIFixedAngleTurntable()).Value, 
			_ => 0, 
		};
	}
}
