using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayRefreshCd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MinRefreshCd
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

	public int MaxRefreshCd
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayRefreshCd GetRootAsILevelPlayRefreshCd(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayRefreshCd(_bb, default);
	}

	public static ILevelPlayRefreshCd GetRootAsILevelPlayRefreshCd(ByteBuffer _bb, ILevelPlayRefreshCd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayRefreshCd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayRefreshCd> CreateILevelPlayRefreshCd(FlatBufferBuilder builder, int MinRefreshCd = 0, int MaxRefreshCd = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxRefreshCd(builder, MaxRefreshCd);
		AddMinRefreshCd(builder, MinRefreshCd);
		return EndILevelPlayRefreshCd(builder);
	}

	public static void StartILevelPlayRefreshCd(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMinRefreshCd(FlatBufferBuilder builder, int minRefreshCd)
	{
		builder.AddInt(0, minRefreshCd, 0);
	}

	public static void AddMaxRefreshCd(FlatBufferBuilder builder, int maxRefreshCd)
	{
		builder.AddInt(1, maxRefreshCd, 0);
	}

	public static Offset<ILevelPlayRefreshCd> EndILevelPlayRefreshCd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayRefreshCd>(builder.EndTable());
	}

	public ILevelPlayRefreshCdT UnPack()
	{
		ILevelPlayRefreshCdT levelPlayRefreshCdT = new ILevelPlayRefreshCdT();
		UnPackTo(levelPlayRefreshCdT);
		return levelPlayRefreshCdT;
	}

	public void UnPackTo(ILevelPlayRefreshCdT _o)
	{
		_o.MinRefreshCd = MinRefreshCd;
		_o.MaxRefreshCd = MaxRefreshCd;
	}

	public static Offset<ILevelPlayRefreshCd> Pack(FlatBufferBuilder builder, ILevelPlayRefreshCdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayRefreshCd(builder, _o.MinRefreshCd, _o.MaxRefreshCd);
	}
}
