using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPosType_UnionUnion
{
	public IResetPosType_Union Type { get; set; }

	public object Value { get; set; }

	public IResetPosType_UnionUnion()
	{
		Type = IResetPosType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResetPosTypeT AsIResetPosType()
	{
		return As<IResetPosTypeT>();
	}

	public static IResetPosType_UnionUnion FromIResetPosType(IResetPosTypeT _iresetpostype)
	{
		return new IResetPosType_UnionUnion
		{
			Type = IResetPosType_Union.IResetPosType,
			Value = _iresetpostype
		};
	}

	public IResetPosByPosEntityT AsIResetPosByPosEntity()
	{
		return As<IResetPosByPosEntityT>();
	}

	public static IResetPosType_UnionUnion FromIResetPosByPosEntity(IResetPosByPosEntityT _iresetposbyposentity)
	{
		return new IResetPosType_UnionUnion
		{
			Type = IResetPosType_Union.IResetPosByPosEntity,
			Value = _iresetposbyposentity
		};
	}

	public IResetPosByResetPointT AsIResetPosByResetPoint()
	{
		return As<IResetPosByResetPointT>();
	}

	public static IResetPosType_UnionUnion FromIResetPosByResetPoint(IResetPosByResetPointT _iresetposbyresetpoint)
	{
		return new IResetPosType_UnionUnion
		{
			Type = IResetPosType_Union.IResetPosByResetPoint,
			Value = _iresetposbyresetpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IResetPosType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IResetPosType_Union.IResetPosType => IResetPosType.Pack(builder, _o.AsIResetPosType()).Value, 
			IResetPosType_Union.IResetPosByPosEntity => IResetPosByPosEntity.Pack(builder, _o.AsIResetPosByPosEntity()).Value, 
			IResetPosType_Union.IResetPosByResetPoint => IResetPosByResetPoint.Pack(builder, _o.AsIResetPosByResetPoint()).Value, 
			_ => 0, 
		};
	}
}
