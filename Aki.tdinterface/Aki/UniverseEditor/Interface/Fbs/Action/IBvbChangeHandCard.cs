using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbChangeHandCard : IFlatbufferObject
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

	public static IBvbChangeHandCard GetRootAsIBvbChangeHandCard(ByteBuffer _bb)
	{
		return GetRootAsIBvbChangeHandCard(_bb, default);
	}

	public static IBvbChangeHandCard GetRootAsIBvbChangeHandCard(ByteBuffer _bb, IBvbChangeHandCard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbChangeHandCard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbChangeHandCard> CreateIBvbChangeHandCard(FlatBufferBuilder builder, EBvbPlayerOperationType Type = EBvbPlayerOperationType.BvbDeploy, int HandCardIndex = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHandCardIndex(builder, HandCardIndex);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIBvbChangeHandCard(builder);
	}

	public static void StartIBvbChangeHandCard(FlatBufferBuilder builder)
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

	public static Offset<IBvbChangeHandCard> EndIBvbChangeHandCard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbChangeHandCard>(builder.EndTable());
	}

	public IBvbChangeHandCardT UnPack()
	{
		IBvbChangeHandCardT bvbChangeHandCardT = new IBvbChangeHandCardT();
		UnPackTo(bvbChangeHandCardT);
		return bvbChangeHandCardT;
	}

	public void UnPackTo(IBvbChangeHandCardT _o)
	{
		_o.Type = Type;
		_o.HandCardIndex = HandCardIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IBvbChangeHandCard> Pack(FlatBufferBuilder builder, IBvbChangeHandCardT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbChangeHandCard(builder, _o.Type, _o.HandCardIndex, _o.NullMask);
	}
}
