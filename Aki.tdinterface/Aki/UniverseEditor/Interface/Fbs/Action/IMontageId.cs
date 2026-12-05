using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MontageId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsAbp
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IMontageId GetRootAsIMontageId(ByteBuffer _bb)
	{
		return GetRootAsIMontageId(_bb, default);
	}

	public static IMontageId GetRootAsIMontageId(ByteBuffer _bb, IMontageId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMontageId> CreateIMontageId(FlatBufferBuilder builder, int MontageId = 0, bool IsAbp = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMontageId(builder, MontageId);
		AddNullMask(builder, NullMask);
		AddIsAbp(builder, IsAbp);
		return EndIMontageId(builder);
	}

	public static void StartIMontageId(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMontageId(FlatBufferBuilder builder, int montageId)
	{
		builder.AddInt(0, montageId, 0);
	}

	public static void AddIsAbp(FlatBufferBuilder builder, bool isAbp)
	{
		builder.AddBool(1, isAbp, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMontageId> EndIMontageId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageId>(builder.EndTable());
	}

	public IMontageIdT UnPack()
	{
		IMontageIdT montageIdT = new IMontageIdT();
		UnPackTo(montageIdT);
		return montageIdT;
	}

	public void UnPackTo(IMontageIdT _o)
	{
		_o.MontageId = MontageId;
		_o.IsAbp = IsAbp;
		_o.NullMask = NullMask;
	}

	public static Offset<IMontageId> Pack(FlatBufferBuilder builder, IMontageIdT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMontageId(builder, _o.MontageId, _o.IsAbp, _o.NullMask);
	}
}
