using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFillConfigUnion
{
	public TFillConfig Type { get; set; }

	public object Value { get; set; }

	public TFillConfigUnion()
	{
		Type = TFillConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDirectionFillT AsIDirectionFill()
	{
		return As<IDirectionFillT>();
	}

	public static TFillConfigUnion FromIDirectionFill(IDirectionFillT _idirectionfill)
	{
		return new TFillConfigUnion
		{
			Type = TFillConfig.IDirectionFill,
			Value = _idirectionfill
		};
	}

	public IFixedFillT AsIFixedFill()
	{
		return As<IFixedFillT>();
	}

	public static TFillConfigUnion FromIFixedFill(IFixedFillT _ifixedfill)
	{
		return new TFillConfigUnion
		{
			Type = TFillConfig.IFixedFill,
			Value = _ifixedfill
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFillConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFillConfig.IDirectionFill => IDirectionFill.Pack(builder, _o.AsIDirectionFill()).Value, 
			TFillConfig.IFixedFill => IFixedFill.Pack(builder, _o.AsIFixedFill()).Value, 
			_ => 0, 
		};
	}
}
