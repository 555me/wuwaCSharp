using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ICustomOnlineRefresh : IFlatbufferObject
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

	public ISingleOnlineRefresh? SingleOnlineRefresh
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISingleOnlineRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMultiplayerRefresh? MultiplayerRefresh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMultiplayerRefresh).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomOnlineRefresh GetRootAsICustomOnlineRefresh(ByteBuffer _bb)
	{
		return GetRootAsICustomOnlineRefresh(_bb, default);
	}

	public static ICustomOnlineRefresh GetRootAsICustomOnlineRefresh(ByteBuffer _bb, ICustomOnlineRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomOnlineRefresh __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomOnlineRefresh> CreateICustomOnlineRefresh(FlatBufferBuilder builder, ELevelPlayRefreshType Type = ELevelPlayRefreshType.None, Offset<ISingleOnlineRefresh> SingleOnlineRefreshOffset = default(Offset<ISingleOnlineRefresh>), Offset<IMultiplayerRefresh> MultiplayerRefreshOffset = default(Offset<IMultiplayerRefresh>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMultiplayerRefresh(builder, MultiplayerRefreshOffset);
		AddSingleOnlineRefresh(builder, SingleOnlineRefreshOffset);
		AddType(builder, Type);
		return EndICustomOnlineRefresh(builder);
	}

	public static void StartICustomOnlineRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRefreshType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSingleOnlineRefresh(FlatBufferBuilder builder, Offset<ISingleOnlineRefresh> singleOnlineRefreshOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, singleOnlineRefreshOffset.Value, 0);
	}

	public static void AddMultiplayerRefresh(FlatBufferBuilder builder, Offset<IMultiplayerRefresh> multiplayerRefreshOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, multiplayerRefreshOffset.Value, 0);
	}

	public static Offset<ICustomOnlineRefresh> EndICustomOnlineRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomOnlineRefresh>(builder.EndTable());
	}

	public ICustomOnlineRefreshT UnPack()
	{
		ICustomOnlineRefreshT customOnlineRefreshT = new ICustomOnlineRefreshT();
		UnPackTo(customOnlineRefreshT);
		return customOnlineRefreshT;
	}

	public void UnPackTo(ICustomOnlineRefreshT _o)
	{
		_o.Type = Type;
		_o.SingleOnlineRefresh = (SingleOnlineRefresh.HasValue ? SingleOnlineRefresh.Value.UnPack() : null);
		_o.MultiplayerRefresh = (MultiplayerRefresh.HasValue ? MultiplayerRefresh.Value.UnPack() : null);
	}

	public static Offset<ICustomOnlineRefresh> Pack(FlatBufferBuilder builder, ICustomOnlineRefreshT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISingleOnlineRefresh> singleOnlineRefreshOffset = ((_o.SingleOnlineRefresh == null) ? default(Offset<ISingleOnlineRefresh>) : ISingleOnlineRefresh.Pack(builder, _o.SingleOnlineRefresh));
		Offset<IMultiplayerRefresh> multiplayerRefreshOffset = ((_o.MultiplayerRefresh == null) ? default(Offset<IMultiplayerRefresh>) : IMultiplayerRefresh.Pack(builder, _o.MultiplayerRefresh));
		return CreateICustomOnlineRefresh(builder, _o.Type, singleOnlineRefreshOffset, multiplayerRefreshOffset);
	}
}
