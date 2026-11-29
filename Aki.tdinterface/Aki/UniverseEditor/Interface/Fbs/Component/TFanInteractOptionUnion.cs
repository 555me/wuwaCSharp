using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFanInteractOptionUnion
{
	public TFanInteractOption Type { get; set; }

	public object Value { get; set; }

	public TFanInteractOptionUnion()
	{
		Type = TFanInteractOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFanInteractByFKeyT AsIFanInteractByFKey()
	{
		return As<IFanInteractByFKeyT>();
	}

	public static TFanInteractOptionUnion FromIFanInteractByFKey(IFanInteractByFKeyT _ifaninteractbyfkey)
	{
		return new TFanInteractOptionUnion
		{
			Type = TFanInteractOption.IFanInteractByFKey,
			Value = _ifaninteractbyfkey
		};
	}

	public IFanInteractByHitT AsIFanInteractByHit()
	{
		return As<IFanInteractByHitT>();
	}

	public static TFanInteractOptionUnion FromIFanInteractByHit(IFanInteractByHitT _ifaninteractbyhit)
	{
		return new TFanInteractOptionUnion
		{
			Type = TFanInteractOption.IFanInteractByHit,
			Value = _ifaninteractbyhit
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFanInteractOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFanInteractOption.IFanInteractByFKey => IFanInteractByFKey.Pack(builder, _o.AsIFanInteractByFKey()).Value, 
			TFanInteractOption.IFanInteractByHit => IFanInteractByHit.Pack(builder, _o.AsIFanInteractByHit()).Value, 
			_ => 0, 
		};
	}
}
