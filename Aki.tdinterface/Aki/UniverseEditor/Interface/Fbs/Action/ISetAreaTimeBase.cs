using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAreaTimeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetAreaTime Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetAreaTime.Lock;
			}
			return (ESetAreaTime)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetAreaTimeBase GetRootAsISetAreaTimeBase(ByteBuffer _bb)
	{
		return GetRootAsISetAreaTimeBase(_bb, default);
	}

	public static ISetAreaTimeBase GetRootAsISetAreaTimeBase(ByteBuffer _bb, ISetAreaTimeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAreaTimeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
