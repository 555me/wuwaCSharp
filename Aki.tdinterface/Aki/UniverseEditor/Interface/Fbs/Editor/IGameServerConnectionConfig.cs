using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IGameServerConnectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LocalGameServerNode
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LocalGameServerApiPort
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

	public int LocalGameServerLoginPort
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

	public static IGameServerConnectionConfig GetRootAsIGameServerConnectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIGameServerConnectionConfig(_bb, default);
	}

	public static IGameServerConnectionConfig GetRootAsIGameServerConnectionConfig(ByteBuffer _bb, IGameServerConnectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameServerConnectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLocalGameServerNodeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLocalGameServerNodeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IGameServerConnectionConfig> CreateIGameServerConnectionConfig(FlatBufferBuilder builder, StringOffset LocalGameServerNodeOffset = default(StringOffset), int LocalGameServerApiPort = 0, int LocalGameServerLoginPort = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLocalGameServerLoginPort(builder, LocalGameServerLoginPort);
		AddLocalGameServerApiPort(builder, LocalGameServerApiPort);
		AddLocalGameServerNode(builder, LocalGameServerNodeOffset);
		AddNullMask(builder, NullMask);
		return EndIGameServerConnectionConfig(builder);
	}

	public static void StartIGameServerConnectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLocalGameServerNode(FlatBufferBuilder builder, StringOffset localGameServerNodeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, localGameServerNodeOffset.Value, 0);
	}

	public static void AddLocalGameServerApiPort(FlatBufferBuilder builder, int localGameServerApiPort)
	{
		builder.AddInt(1, localGameServerApiPort, 0);
	}

	public static void AddLocalGameServerLoginPort(FlatBufferBuilder builder, int localGameServerLoginPort)
	{
		builder.AddInt(2, localGameServerLoginPort, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IGameServerConnectionConfig> EndIGameServerConnectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameServerConnectionConfig>(builder.EndTable());
	}

	public IGameServerConnectionConfigT UnPack()
	{
		IGameServerConnectionConfigT gameServerConnectionConfigT = new IGameServerConnectionConfigT();
		UnPackTo(gameServerConnectionConfigT);
		return gameServerConnectionConfigT;
	}

	public void UnPackTo(IGameServerConnectionConfigT _o)
	{
		_o.LocalGameServerNode = LocalGameServerNode;
		_o.LocalGameServerApiPort = LocalGameServerApiPort;
		_o.LocalGameServerLoginPort = LocalGameServerLoginPort;
		_o.NullMask = NullMask;
	}

	public static Offset<IGameServerConnectionConfig> Pack(FlatBufferBuilder builder, IGameServerConnectionConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset localGameServerNodeOffset = ((_o.LocalGameServerNode == null) ? default(StringOffset) : builder.CreateString(_o.LocalGameServerNode));
		return CreateIGameServerConnectionConfig(builder, localGameServerNodeOffset, _o.LocalGameServerApiPort, _o.LocalGameServerLoginPort, _o.NullMask);
	}
}
