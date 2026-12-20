using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechascoutDragLongPress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMechascoutDragType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMechascoutDragType.Instant;
			}
			return (EMechascoutDragType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float LongPressDuration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static IMechascoutDragLongPress GetRootAsIMechascoutDragLongPress(ByteBuffer _bb)
	{
		return GetRootAsIMechascoutDragLongPress(_bb, default);
	}

	public static IMechascoutDragLongPress GetRootAsIMechascoutDragLongPress(ByteBuffer _bb, IMechascoutDragLongPress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechascoutDragLongPress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
