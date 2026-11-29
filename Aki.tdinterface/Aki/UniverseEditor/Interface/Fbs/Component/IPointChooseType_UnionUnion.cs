using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointChooseType_UnionUnion
{
	public IPointChooseType_Union Type { get; set; }

	public object Value { get; set; }

	public IPointChooseType_UnionUnion()
	{
		Type = IPointChooseType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPointChooseTypeT AsIPointChooseType()
	{
		return As<IPointChooseTypeT>();
	}

	public static IPointChooseType_UnionUnion FromIPointChooseType(IPointChooseTypeT _ipointchoosetype)
	{
		return new IPointChooseType_UnionUnion
		{
			Type = IPointChooseType_Union.IPointChooseType,
			Value = _ipointchoosetype
		};
	}

	public ISpawnMonsterPointT AsISpawnMonsterPoint()
	{
		return As<ISpawnMonsterPointT>();
	}

	public static IPointChooseType_UnionUnion FromISpawnMonsterPoint(ISpawnMonsterPointT _ispawnmonsterpoint)
	{
		return new IPointChooseType_UnionUnion
		{
			Type = IPointChooseType_Union.ISpawnMonsterPoint,
			Value = _ispawnmonsterpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPointChooseType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPointChooseType_Union.IPointChooseType => IPointChooseType.Pack(builder, _o.AsIPointChooseType()).Value, 
			IPointChooseType_Union.ISpawnMonsterPoint => ISpawnMonsterPoint.Pack(builder, _o.AsISpawnMonsterPoint()).Value, 
			_ => 0, 
		};
	}
}
