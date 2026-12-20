using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmoteStop : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFxEmoteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFxEmoteType.Play;
			}
			return (EActorFxEmoteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TActorFxEmoteStopSubType StopTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorFxEmoteStopSubType.NONE;
			}
			return (TActorFxEmoteStopSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IActorFxEmoteStop GetRootAsIActorFxEmoteStop(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmoteStop(_bb, default);
	}

	public static IActorFxEmoteStop GetRootAsIActorFxEmoteStop(ByteBuffer _bb, IActorFxEmoteStop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmoteStop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StopType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorFxEmoteStopAll StopTypeAsIActorFxEmoteStopAll()
	{
		return this.StopType<IActorFxEmoteStopAll>().Value;
	}

	public IActorFxEmoteStopSockets StopTypeAsIActorFxEmoteStopSockets()
	{
		return this.StopType<IActorFxEmoteStopSockets>().Value;
	}
}
