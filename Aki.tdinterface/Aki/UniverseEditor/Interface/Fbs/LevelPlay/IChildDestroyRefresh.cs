using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IChildDestroyRefresh : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRefreshType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRefreshType.None;
			}
			return (ELevelPlayRefreshType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MinRefreshCd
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

	public int MaxRefreshCd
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildDestroyRefresh GetRootAsIChildDestroyRefresh(ByteBuffer _bb)
	{
		return GetRootAsIChildDestroyRefresh(_bb, default);
	}

	public static IChildDestroyRefresh GetRootAsIChildDestroyRefresh(ByteBuffer _bb, IChildDestroyRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildDestroyRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChildDestroyRefresh> CreateIChildDestroyRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None, int MinRefreshCd = 0, int MaxRefreshCd = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxRefreshCd(builder, MaxRefreshCd);
		AddMinRefreshCd(builder, MinRefreshCd);
		AddType(builder, Type);
		return EndIChildDestroyRefresh(builder);
	}

	public static void StartIChildDestroyRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinRefreshCd(FlatBufferBuilder builder, int minRefreshCd)
	{
		builder.AddInt(1, minRefreshCd, 0);
	}

	public static void AddMaxRefreshCd(FlatBufferBuilder builder, int maxRefreshCd)
	{
		builder.AddInt(2, maxRefreshCd, 0);
	}

	public static Offset<IChildDestroyRefresh> EndIChildDestroyRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildDestroyRefresh>(builder.EndTable());
	}

	public IChildDestroyRefreshT UnPack()
	{
		IChildDestroyRefreshT childDestroyRefreshT = new IChildDestroyRefreshT();
		UnPackTo(childDestroyRefreshT);
		return childDestroyRefreshT;
	}

	public void UnPackTo(IChildDestroyRefreshT _o)
	{
		_o.Type = Type;
		_o.MinRefreshCd = MinRefreshCd;
		_o.MaxRefreshCd = MaxRefreshCd;
	}

	public static Offset<IChildDestroyRefresh> Pack(FlatBufferBuilder builder, IChildDestroyRefreshT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChildDestroyRefresh(builder, _o.Type, _o.MinRefreshCd, _o.MaxRefreshCd);
	}
}
