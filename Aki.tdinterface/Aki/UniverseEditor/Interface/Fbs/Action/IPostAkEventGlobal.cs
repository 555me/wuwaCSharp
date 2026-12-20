using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEventGlobal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPostAkEvent Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPostAkEvent.Global;
			}
			return (EPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IPostAkEventGlobal GetRootAsIPostAkEventGlobal(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEventGlobal(_bb, default);
	}

	public static IPostAkEventGlobal GetRootAsIPostAkEventGlobal(ByteBuffer _bb, IPostAkEventGlobal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEventGlobal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
