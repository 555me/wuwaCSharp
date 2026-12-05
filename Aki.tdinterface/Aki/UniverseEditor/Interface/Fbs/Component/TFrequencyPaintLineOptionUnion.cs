using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFrequencyPaintLineOptionUnion
{
	public TFrequencyPaintLineOption Type { get; set; }

	public object Value { get; set; }

	public TFrequencyPaintLineOptionUnion()
	{
		Type = TFrequencyPaintLineOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFrequencyPaintConnectLineT AsIFrequencyPaintConnectLine()
	{
		return As<IFrequencyPaintConnectLineT>();
	}

	public static TFrequencyPaintLineOptionUnion FromIFrequencyPaintConnectLine(IFrequencyPaintConnectLineT _ifrequencypaintconnectline)
	{
		return new TFrequencyPaintLineOptionUnion
		{
			Type = TFrequencyPaintLineOption.IFrequencyPaintConnectLine,
			Value = _ifrequencypaintconnectline
		};
	}

	public IFrequencyPaintEncloseLineT AsIFrequencyPaintEncloseLine()
	{
		return As<IFrequencyPaintEncloseLineT>();
	}

	public static TFrequencyPaintLineOptionUnion FromIFrequencyPaintEncloseLine(IFrequencyPaintEncloseLineT _ifrequencypaintencloseline)
	{
		return new TFrequencyPaintLineOptionUnion
		{
			Type = TFrequencyPaintLineOption.IFrequencyPaintEncloseLine,
			Value = _ifrequencypaintencloseline
		};
	}

	public IFrequencyPaintStraightLineT AsIFrequencyPaintStraightLine()
	{
		return As<IFrequencyPaintStraightLineT>();
	}

	public static TFrequencyPaintLineOptionUnion FromIFrequencyPaintStraightLine(IFrequencyPaintStraightLineT _ifrequencypaintstraightline)
	{
		return new TFrequencyPaintLineOptionUnion
		{
			Type = TFrequencyPaintLineOption.IFrequencyPaintStraightLine,
			Value = _ifrequencypaintstraightline
		};
	}

	public IFrequencyPaintStrokeLineT AsIFrequencyPaintStrokeLine()
	{
		return As<IFrequencyPaintStrokeLineT>();
	}

	public static TFrequencyPaintLineOptionUnion FromIFrequencyPaintStrokeLine(IFrequencyPaintStrokeLineT _ifrequencypaintstrokeline)
	{
		return new TFrequencyPaintLineOptionUnion
		{
			Type = TFrequencyPaintLineOption.IFrequencyPaintStrokeLine,
			Value = _ifrequencypaintstrokeline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFrequencyPaintLineOptionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFrequencyPaintLineOption.IFrequencyPaintConnectLine => IFrequencyPaintConnectLine.Pack(builder, _o.AsIFrequencyPaintConnectLine()).Value, 
			TFrequencyPaintLineOption.IFrequencyPaintEncloseLine => IFrequencyPaintEncloseLine.Pack(builder, _o.AsIFrequencyPaintEncloseLine()).Value, 
			TFrequencyPaintLineOption.IFrequencyPaintStraightLine => IFrequencyPaintStraightLine.Pack(builder, _o.AsIFrequencyPaintStraightLine()).Value, 
			TFrequencyPaintLineOption.IFrequencyPaintStrokeLine => IFrequencyPaintStrokeLine.Pack(builder, _o.AsIFrequencyPaintStrokeLine()).Value, 
			_ => 0, 
		};
	}
}
