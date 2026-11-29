using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TFastReturnPosUnion
{
	public TFastReturnPos Type { get; set; }

	public object Value { get; set; }

	public TFastReturnPosUnion()
	{
		Type = TFastReturnPos.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFastReturnEntityPosT AsIFastReturnEntityPos()
	{
		return As<IFastReturnEntityPosT>();
	}

	public static TFastReturnPosUnion FromIFastReturnEntityPos(IFastReturnEntityPosT _ifastreturnentitypos)
	{
		return new TFastReturnPosUnion
		{
			Type = TFastReturnPos.IFastReturnEntityPos,
			Value = _ifastreturnentitypos
		};
	}

	public IFastReturnGravityEntityPosT AsIFastReturnGravityEntityPos()
	{
		return As<IFastReturnGravityEntityPosT>();
	}

	public static TFastReturnPosUnion FromIFastReturnGravityEntityPos(IFastReturnGravityEntityPosT _ifastreturngravityentitypos)
	{
		return new TFastReturnPosUnion
		{
			Type = TFastReturnPos.IFastReturnGravityEntityPos,
			Value = _ifastreturngravityentitypos
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFastReturnPosUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFastReturnPos.IFastReturnEntityPos => IFastReturnEntityPos.Pack(builder, _o.AsIFastReturnEntityPos()).Value, 
			TFastReturnPos.IFastReturnGravityEntityPos => IFastReturnGravityEntityPos.Pack(builder, _o.AsIFastReturnGravityEntityPos()).Value, 
			_ => 0, 
		};
	}
}
