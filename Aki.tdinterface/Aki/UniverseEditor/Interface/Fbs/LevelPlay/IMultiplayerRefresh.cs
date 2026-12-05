using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IMultiplayerRefresh : IFlatbufferObject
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

	public int AllPlayerAwardedRefreshTime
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

	public int AnyPlayerAwardedRefreshTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IMultiplayerRefresh GetRootAsIMultiplayerRefresh(ByteBuffer _bb)
	{
		return GetRootAsIMultiplayerRefresh(_bb, default);
	}

	public static IMultiplayerRefresh GetRootAsIMultiplayerRefresh(ByteBuffer _bb, IMultiplayerRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMultiplayerRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMultiplayerRefresh> CreateIMultiplayerRefresh(FlatBufferBuilder builder, int CompletedRefreshTime = 0, int AllPlayerAwardedRefreshTime = 0, int AnyPlayerAwardedRefreshTime = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAnyPlayerAwardedRefreshTime(builder, AnyPlayerAwardedRefreshTime);
		AddAllPlayerAwardedRefreshTime(builder, AllPlayerAwardedRefreshTime);
		AddCompletedRefreshTime(builder, CompletedRefreshTime);
		AddNullMask(builder, NullMask);
		return EndIMultiplayerRefresh(builder);
	}

	public static void StartIMultiplayerRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCompletedRefreshTime(FlatBufferBuilder builder, int completedRefreshTime)
	{
		builder.AddInt(0, completedRefreshTime, 0);
	}

	public static void AddAllPlayerAwardedRefreshTime(FlatBufferBuilder builder, int allPlayerAwardedRefreshTime)
	{
		builder.AddInt(1, allPlayerAwardedRefreshTime, 0);
	}

	public static void AddAnyPlayerAwardedRefreshTime(FlatBufferBuilder builder, int anyPlayerAwardedRefreshTime)
	{
		builder.AddInt(2, anyPlayerAwardedRefreshTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMultiplayerRefresh> EndIMultiplayerRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMultiplayerRefresh>(builder.EndTable());
	}

	public IMultiplayerRefreshT UnPack()
	{
		IMultiplayerRefreshT multiplayerRefreshT = new IMultiplayerRefreshT();
		UnPackTo(multiplayerRefreshT);
		return multiplayerRefreshT;
	}

	public void UnPackTo(IMultiplayerRefreshT _o)
	{
		_o.CompletedRefreshTime = CompletedRefreshTime;
		_o.AllPlayerAwardedRefreshTime = AllPlayerAwardedRefreshTime;
		_o.AnyPlayerAwardedRefreshTime = AnyPlayerAwardedRefreshTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IMultiplayerRefresh> Pack(FlatBufferBuilder builder, IMultiplayerRefreshT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMultiplayerRefresh(builder, _o.CompletedRefreshTime, _o.AllPlayerAwardedRefreshTime, _o.AnyPlayerAwardedRefreshTime, _o.NullMask);
	}
}
