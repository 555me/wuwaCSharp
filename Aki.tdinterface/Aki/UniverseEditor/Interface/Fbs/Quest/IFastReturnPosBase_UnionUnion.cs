using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFastReturnPosBase_UnionUnion
{
	public IFastReturnPosBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFastReturnPosBase_UnionUnion()
	{
		Type = IFastReturnPosBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFastReturnPosBaseT AsIFastReturnPosBase()
	{
		return As<IFastReturnPosBaseT>();
	}

	public static IFastReturnPosBase_UnionUnion FromIFastReturnPosBase(IFastReturnPosBaseT _ifastreturnposbase)
	{
		return new IFastReturnPosBase_UnionUnion
		{
			Type = IFastReturnPosBase_Union.IFastReturnPosBase,
			Value = _ifastreturnposbase
		};
	}

	public IFastReturnEntityPosT AsIFastReturnEntityPos()
	{
		return As<IFastReturnEntityPosT>();
	}

	public static IFastReturnPosBase_UnionUnion FromIFastReturnEntityPos(IFastReturnEntityPosT _ifastreturnentitypos)
	{
		return new IFastReturnPosBase_UnionUnion
		{
			Type = IFastReturnPosBase_Union.IFastReturnEntityPos,
			Value = _ifastreturnentitypos
		};
	}

	public IFastReturnGravityEntityPosT AsIFastReturnGravityEntityPos()
	{
		return As<IFastReturnGravityEntityPosT>();
	}

	public static IFastReturnPosBase_UnionUnion FromIFastReturnGravityEntityPos(IFastReturnGravityEntityPosT _ifastreturngravityentitypos)
	{
		return new IFastReturnPosBase_UnionUnion
		{
			Type = IFastReturnPosBase_Union.IFastReturnGravityEntityPos,
			Value = _ifastreturngravityentitypos
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFastReturnPosBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFastReturnPosBase_Union.IFastReturnPosBase => IFastReturnPosBase.Pack(builder, _o.AsIFastReturnPosBase()).Value, 
			IFastReturnPosBase_Union.IFastReturnEntityPos => IFastReturnEntityPos.Pack(builder, _o.AsIFastReturnEntityPos()).Value, 
			IFastReturnPosBase_Union.IFastReturnGravityEntityPos => IFastReturnGravityEntityPos.Pack(builder, _o.AsIFastReturnGravityEntityPos()).Value, 
			_ => 0, 
		};
	}
}
