using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ISingleOnlineRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CompletedRefreshTime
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

	public int AwardedRefreshTime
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

	public static ISingleOnlineRefresh GetRootAsISingleOnlineRefresh(ByteBuffer _bb)
	{
		return GetRootAsISingleOnlineRefresh(_bb, default);
	}

	public static ISingleOnlineRefresh GetRootAsISingleOnlineRefresh(ByteBuffer _bb, ISingleOnlineRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISingleOnlineRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISingleOnlineRefresh> CreateISingleOnlineRefresh(FlatBufferBuilder builder, int CompletedRefreshTime = 0, int AwardedRefreshTime = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAwardedRefreshTime(builder, AwardedRefreshTime);
		AddCompletedRefreshTime(builder, CompletedRefreshTime);
		AddNullMask(builder, NullMask);
		return EndISingleOnlineRefresh(builder);
	}

	public static void StartISingleOnlineRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCompletedRefreshTime(FlatBufferBuilder builder, int completedRefreshTime)
	{
		builder.AddInt(0, completedRefreshTime, 0);
	}

	public static void AddAwardedRefreshTime(FlatBufferBuilder builder, int awardedRefreshTime)
	{
		builder.AddInt(1, awardedRefreshTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISingleOnlineRefresh> EndISingleOnlineRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISingleOnlineRefresh>(builder.EndTable());
	}

	public ISingleOnlineRefreshT UnPack()
	{
		ISingleOnlineRefreshT singleOnlineRefreshT = new ISingleOnlineRefreshT();
		UnPackTo(singleOnlineRefreshT);
		return singleOnlineRefreshT;
	}

	public void UnPackTo(ISingleOnlineRefreshT _o)
	{
		_o.CompletedRefreshTime = CompletedRefreshTime;
		_o.AwardedRefreshTime = AwardedRefreshTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISingleOnlineRefresh> Pack(FlatBufferBuilder builder, ISingleOnlineRefreshT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISingleOnlineRefresh(builder, _o.CompletedRefreshTime, _o.AwardedRefreshTime, _o.NullMask);
	}
}
