using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFrequencyPaintLineBase_UnionUnion
{
	public IFrequencyPaintLineBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFrequencyPaintLineBase_UnionUnion()
	{
		Type = IFrequencyPaintLineBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFrequencyPaintLineBaseT AsIFrequencyPaintLineBase()
	{
		return As<IFrequencyPaintLineBaseT>();
	}

	public static IFrequencyPaintLineBase_UnionUnion FromIFrequencyPaintLineBase(IFrequencyPaintLineBaseT _ifrequencypaintlinebase)
	{
		return new IFrequencyPaintLineBase_UnionUnion
		{
			Type = IFrequencyPaintLineBase_Union.IFrequencyPaintLineBase,
			Value = _ifrequencypaintlinebase
		};
	}

	public IFrequencyPaintStraightLineT AsIFrequencyPaintStraightLine()
	{
		return As<IFrequencyPaintStraightLineT>();
	}

	public static IFrequencyPaintLineBase_UnionUnion FromIFrequencyPaintStraightLine(IFrequencyPaintStraightLineT _ifrequencypaintstraightline)
	{
		return new IFrequencyPaintLineBase_UnionUnion
		{
			Type = IFrequencyPaintLineBase_Union.IFrequencyPaintStraightLine,
			Value = _ifrequencypaintstraightline
		};
	}

	public IFrequencyPaintConnectLineT AsIFrequencyPaintConnectLine()
	{
		return As<IFrequencyPaintConnectLineT>();
	}

	public static IFrequencyPaintLineBase_UnionUnion FromIFrequencyPaintConnectLine(IFrequencyPaintConnectLineT _ifrequencypaintconnectline)
	{
		return new IFrequencyPaintLineBase_UnionUnion
		{
			Type = IFrequencyPaintLineBase_Union.IFrequencyPaintConnectLine,
			Value = _ifrequencypaintconnectline
		};
	}

	public IFrequencyPaintEncloseLineT AsIFrequencyPaintEncloseLine()
	{
		return As<IFrequencyPaintEncloseLineT>();
	}

	public static IFrequencyPaintLineBase_UnionUnion FromIFrequencyPaintEncloseLine(IFrequencyPaintEncloseLineT _ifrequencypaintencloseline)
	{
		return new IFrequencyPaintLineBase_UnionUnion
		{
			Type = IFrequencyPaintLineBase_Union.IFrequencyPaintEncloseLine,
			Value = _ifrequencypaintencloseline
		};
	}

	public IFrequencyPaintStrokeLineT AsIFrequencyPaintStrokeLine()
	{
		return As<IFrequencyPaintStrokeLineT>();
	}

	public static IFrequencyPaintLineBase_UnionUnion FromIFrequencyPaintStrokeLine(IFrequencyPaintStrokeLineT _ifrequencypaintstrokeline)
	{
		return new IFrequencyPaintLineBase_UnionUnion
		{
			Type = IFrequencyPaintLineBase_Union.IFrequencyPaintStrokeLine,
			Value = _ifrequencypaintstrokeline
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFrequencyPaintLineBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFrequencyPaintLineBase_Union.IFrequencyPaintLineBase => IFrequencyPaintLineBase.Pack(builder, _o.AsIFrequencyPaintLineBase()).Value, 
			IFrequencyPaintLineBase_Union.IFrequencyPaintStraightLine => IFrequencyPaintStraightLine.Pack(builder, _o.AsIFrequencyPaintStraightLine()).Value, 
			IFrequencyPaintLineBase_Union.IFrequencyPaintConnectLine => IFrequencyPaintConnectLine.Pack(builder, _o.AsIFrequencyPaintConnectLine()).Value, 
			IFrequencyPaintLineBase_Union.IFrequencyPaintEncloseLine => IFrequencyPaintEncloseLine.Pack(builder, _o.AsIFrequencyPaintEncloseLine()).Value, 
			IFrequencyPaintLineBase_Union.IFrequencyPaintStrokeLine => IFrequencyPaintStrokeLine.Pack(builder, _o.AsIFrequencyPaintStrokeLine()).Value, 
			_ => 0, 
		};
	}
}
