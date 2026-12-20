using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBoxAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAkEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAkEventType.Point;
			}
			return (EAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAudioType AudioType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAudioType.AudioAMB;
			}
			return (EAudioType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IBoxAkEvent GetRootAsIBoxAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIBoxAkEvent(_bb, default);
	}

	public static IBoxAkEvent GetRootAsIBoxAkEvent(ByteBuffer _bb, IBoxAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBoxAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
