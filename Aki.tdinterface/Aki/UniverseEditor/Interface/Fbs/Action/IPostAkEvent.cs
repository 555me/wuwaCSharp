using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPostAkEvent EventConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPostAkEvent.NONE;
			}
			return (TPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool PersistWhenExitDungeon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EMusicEventType MusicEventType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMusicEventType.HcMusicBattle;
			}
			return (EMusicEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsBanVehicleRadio
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float FadeOutTimeWhenFlowEnd
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPostAkEvent GetRootAsIPostAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEvent(_bb, default);
	}

	public static IPostAkEvent GetRootAsIPostAkEvent(ByteBuffer _bb, IPostAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPostAkEventGlobal EventConfigAsIPostAkEventGlobal()
	{
		return this.EventConfig<IPostAkEventGlobal>().Value;
	}

	public IPostAkEventMap EventConfigAsIPostAkEventMap()
	{
		return this.EventConfig<IPostAkEventMap>().Value;
	}

	public IPostAkEventMusicSubtitle EventConfigAsIPostAkEventMusicSubtitle()
	{
		return this.EventConfig<IPostAkEventMusicSubtitle>().Value;
	}

	public IPostAkEventTargeted EventConfigAsIPostAkEventTargeted()
	{
		return this.EventConfig<IPostAkEventTargeted>().Value;
	}
}
