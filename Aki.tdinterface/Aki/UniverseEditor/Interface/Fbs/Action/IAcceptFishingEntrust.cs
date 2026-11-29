using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAcceptFishingEntrust : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntrustId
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

	public bool IsAutoTracking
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

	public static IAcceptFishingEntrust GetRootAsIAcceptFishingEntrust(ByteBuffer _bb)
	{
		return GetRootAsIAcceptFishingEntrust(_bb, default);
	}

	public static IAcceptFishingEntrust GetRootAsIAcceptFishingEntrust(ByteBuffer _bb, IAcceptFishingEntrust obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAcceptFishingEntrust __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAcceptFishingEntrust> CreateIAcceptFishingEntrust(FlatBufferBuilder builder, int EntrustId = 0, bool IsAutoTracking = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntrustId(builder, EntrustId);
		AddNullMask(builder, NullMask);
		AddIsAutoTracking(builder, IsAutoTracking);
		return EndIAcceptFishingEntrust(builder);
	}

	public static void StartIAcceptFishingEntrust(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntrustId(FlatBufferBuilder builder, int entrustId)
	{
		builder.AddInt(0, entrustId, 0);
	}

	public static void AddIsAutoTracking(FlatBufferBuilder builder, bool isAutoTracking)
	{
		builder.AddBool(1, isAutoTracking, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IAcceptFishingEntrust> EndIAcceptFishingEntrust(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAcceptFishingEntrust>(builder.EndTable());
	}

	public IAcceptFishingEntrustT UnPack()
	{
		IAcceptFishingEntrustT acceptFishingEntrustT = new IAcceptFishingEntrustT();
		UnPackTo(acceptFishingEntrustT);
		return acceptFishingEntrustT;
	}

	public void UnPackTo(IAcceptFishingEntrustT _o)
	{
		_o.EntrustId = EntrustId;
		_o.IsAutoTracking = IsAutoTracking;
		_o.NullMask = NullMask;
	}

	public static Offset<IAcceptFishingEntrust> Pack(FlatBufferBuilder builder, IAcceptFishingEntrustT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAcceptFishingEntrust(builder, _o.EntrustId, _o.IsAutoTracking, _o.NullMask);
	}
}
