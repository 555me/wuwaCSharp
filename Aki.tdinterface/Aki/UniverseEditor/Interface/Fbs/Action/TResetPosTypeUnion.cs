using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TResetPosTypeUnion
{
	public TResetPosType Type { get; set; }

	public object Value { get; set; }

	public TResetPosTypeUnion()
	{
		Type = TResetPosType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResetPosByPosEntityT AsIResetPosByPosEntity()
	{
		return As<IResetPosByPosEntityT>();
	}

	public static TResetPosTypeUnion FromIResetPosByPosEntity(IResetPosByPosEntityT _iresetposbyposentity)
	{
		return new TResetPosTypeUnion
		{
			Type = TResetPosType.IResetPosByPosEntity,
			Value = _iresetposbyposentity
		};
	}

	public IResetPosByResetPointT AsIResetPosByResetPoint()
	{
		return As<IResetPosByResetPointT>();
	}

	public static TResetPosTypeUnion FromIResetPosByResetPoint(IResetPosByResetPointT _iresetposbyresetpoint)
	{
		return new TResetPosTypeUnion
		{
			Type = TResetPosType.IResetPosByResetPoint,
			Value = _iresetposbyresetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TResetPosTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TResetPosType.IResetPosByPosEntity => IResetPosByPosEntity.Pack(builder, _o.AsIResetPosByPosEntity()).Value, 
			TResetPosType.IResetPosByResetPoint => IResetPosByResetPoint.Pack(builder, _o.AsIResetPosByResetPoint()).Value, 
			_ => 0, 
		};
	}
}
