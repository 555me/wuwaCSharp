using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityAudioComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TAkEventType AkEventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAkEventType.NONE;
			}
			return (TAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAudioRangeType AudioRangeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAudioRangeType.SceneActorRefComp;
			}
			return (EAudioRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEntityAudioComponent GetRootAsIEntityAudioComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityAudioComponent(_bb, default);
	}

	public static IEntityAudioComponent GetRootAsIEntityAudioComponent(ByteBuffer _bb, IEntityAudioComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityAudioComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AkEventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxAkEvent AkEventTypeAsIBoxAkEvent()
	{
		return this.AkEventType<IBoxAkEvent>().Value;
	}

	public IDefaultAkEvent AkEventTypeAsIDefaultAkEvent()
	{
		return this.AkEventType<IDefaultAkEvent>().Value;
	}

	public IPointAkEvent AkEventTypeAsIPointAkEvent()
	{
		return this.AkEventType<IPointAkEvent>().Value;
	}
}
