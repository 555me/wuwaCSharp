using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IConnectionGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EditorPort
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

	public int GameClientGmPort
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

	public IConnectionIpEndPoint? P4Proxy
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectionIpEndPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGameServerConnectionConfig? GameServerConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IGameServerConnectionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConnectionGroup GetRootAsIConnectionGroup(ByteBuffer _bb)
	{
		return GetRootAsIConnectionGroup(_bb, default);
	}

	public static IConnectionGroup GetRootAsIConnectionGroup(ByteBuffer _bb, IConnectionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConnectionGroup> CreateIConnectionGroup(FlatBufferBuilder builder, int EditorPort = 0, int GameClientGmPort = 0, Offset<IConnectionIpEndPoint> P4ProxyOffset = default(Offset<IConnectionIpEndPoint>), Offset<IGameServerConnectionConfig> GameServerConfigOffset = default(Offset<IGameServerConnectionConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGameServerConfig(builder, GameServerConfigOffset);
		AddP4Proxy(builder, P4ProxyOffset);
		AddGameClientGmPort(builder, GameClientGmPort);
		AddEditorPort(builder, EditorPort);
		return EndIConnectionGroup(builder);
	}

	public static void StartIConnectionGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEditorPort(FlatBufferBuilder builder, int editorPort)
	{
		builder.AddInt(0, editorPort, 0);
	}

	public static void AddGameClientGmPort(FlatBufferBuilder builder, int gameClientGmPort)
	{
		builder.AddInt(1, gameClientGmPort, 0);
	}

	public static void AddP4Proxy(FlatBufferBuilder builder, Offset<IConnectionIpEndPoint> p4ProxyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, p4ProxyOffset.Value, 0);
	}

	public static void AddGameServerConfig(FlatBufferBuilder builder, Offset<IGameServerConnectionConfig> gameServerConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, gameServerConfigOffset.Value, 0);
	}

	public static Offset<IConnectionGroup> EndIConnectionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectionGroup>(builder.EndTable());
	}

	public IConnectionGroupT UnPack()
	{
		IConnectionGroupT connectionGroupT = new IConnectionGroupT();
		UnPackTo(connectionGroupT);
		return connectionGroupT;
	}

	public void UnPackTo(IConnectionGroupT _o)
	{
		_o.EditorPort = EditorPort;
		_o.GameClientGmPort = GameClientGmPort;
		_o.P4Proxy = (P4Proxy.HasValue ? P4Proxy.Value.UnPack() : null);
		_o.GameServerConfig = (GameServerConfig.HasValue ? GameServerConfig.Value.UnPack() : null);
	}

	public static Offset<IConnectionGroup> Pack(FlatBufferBuilder builder, IConnectionGroupT _o)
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
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConnectionIpEndPoint> p4ProxyOffset = ((_o.P4Proxy == null) ? default(Offset<IConnectionIpEndPoint>) : IConnectionIpEndPoint.Pack(builder, _o.P4Proxy));
		Offset<IGameServerConnectionConfig> gameServerConfigOffset = ((_o.GameServerConfig == null) ? default(Offset<IGameServerConnectionConfig>) : IGameServerConnectionConfig.Pack(builder, _o.GameServerConfig));
		return CreateIConnectionGroup(builder, _o.EditorPort, _o.GameClientGmPort, p4ProxyOffset, gameServerConfigOffset);
	}
}
