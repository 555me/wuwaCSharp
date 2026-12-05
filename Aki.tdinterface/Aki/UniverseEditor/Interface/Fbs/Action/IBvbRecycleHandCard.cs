using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbRecycleHandCard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return (EBvbPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HandCardIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbRecycleHandCard GetRootAsIBvbRecycleHandCard(ByteBuffer _bb)
	{
		return GetRootAsIBvbRecycleHandCard(_bb, default);
	}

	public static IBvbRecycleHandCard GetRootAsIBvbRecycleHandCard(ByteBuffer _bb, IBvbRecycleHandCard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbRecycleHandCard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbRecycleHandCard> CreateIBvbRecycleHandCard(FlatBufferBuilder builder, EBvbPlayerOperationType Type = EBvbPlayerOperationType.BvbDeploy, int HandCardIndex = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHandCardIndex(builder, HandCardIndex);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIBvbRecycleHandCard(builder);
	}

	public static void StartIBvbRecycleHandCard(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHandCardIndex(FlatBufferBuilder builder, int handCardIndex)
	{
		builder.AddInt(1, handCardIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IBvbRecycleHandCard> EndIBvbRecycleHandCard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbRecycleHandCard>(builder.EndTable());
	}

	public IBvbRecycleHandCardT UnPack()
	{
		IBvbRecycleHandCardT bvbRecycleHandCardT = new IBvbRecycleHandCardT();
		UnPackTo(bvbRecycleHandCardT);
		return bvbRecycleHandCardT;
	}

	public void UnPackTo(IBvbRecycleHandCardT _o)
	{
		_o.Type = Type;
		_o.HandCardIndex = HandCardIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IBvbRecycleHandCard> Pack(FlatBufferBuilder builder, IBvbRecycleHandCardT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbRecycleHandCard(builder, _o.Type, _o.HandCardIndex, _o.NullMask);
	}
}
