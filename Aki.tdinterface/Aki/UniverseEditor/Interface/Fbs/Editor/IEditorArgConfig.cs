using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorArgConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ExecCmds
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

	public string LocalGameServerStartPort
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LocalGameServerNode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TsEditorServicePort
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IgnoreStartupCheck
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DisablePopEditorSaviorOnError
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DisableAutoStartServer
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UseTemp
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PipelineServerLogStamp
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorArgConfig GetRootAsIEditorArgConfig(ByteBuffer _bb)
	{
		return GetRootAsIEditorArgConfig(_bb, default);
	}

	public static IEditorArgConfig GetRootAsIEditorArgConfig(ByteBuffer _bb, IEditorArgConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorArgConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetExecCmdsBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetExecCmdsArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetLocalGameServerStartPortBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetLocalGameServerStartPortArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetLocalGameServerNodeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetLocalGameServerNodeArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTsEditorServicePortBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTsEditorServicePortArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetIgnoreStartupCheckBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIgnoreStartupCheckArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetDisablePopEditorSaviorOnErrorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDisablePopEditorSaviorOnErrorArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetDisableAutoStartServerBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDisableAutoStartServerArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetUseTempBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetUseTempArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Span<byte> GetPipelineServerLogStampBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetPipelineServerLogStampArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public static Offset<IEditorArgConfig> CreateIEditorArgConfig(FlatBufferBuilder builder, StringOffset ExecCmdsOffset = default(StringOffset), StringOffset LocalGameServerStartPortOffset = default(StringOffset), StringOffset LocalGameServerNodeOffset = default(StringOffset), StringOffset TsEditorServicePortOffset = default(StringOffset), StringOffset IgnoreStartupCheckOffset = default(StringOffset), StringOffset DisablePopEditorSaviorOnErrorOffset = default(StringOffset), StringOffset DisableAutoStartServerOffset = default(StringOffset), StringOffset UseTempOffset = default(StringOffset), StringOffset PipelineServerLogStampOffset = default(StringOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddPipelineServerLogStamp(builder, PipelineServerLogStampOffset);
		AddUseTemp(builder, UseTempOffset);
		AddDisableAutoStartServer(builder, DisableAutoStartServerOffset);
		AddDisablePopEditorSaviorOnError(builder, DisablePopEditorSaviorOnErrorOffset);
		AddIgnoreStartupCheck(builder, IgnoreStartupCheckOffset);
		AddTsEditorServicePort(builder, TsEditorServicePortOffset);
		AddLocalGameServerNode(builder, LocalGameServerNodeOffset);
		AddLocalGameServerStartPort(builder, LocalGameServerStartPortOffset);
		AddExecCmds(builder, ExecCmdsOffset);
		return EndIEditorArgConfig(builder);
	}

	public static void StartIEditorArgConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddExecCmds(FlatBufferBuilder builder, StringOffset execCmdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, execCmdsOffset.Value, 0);
	}

	public static void AddLocalGameServerStartPort(FlatBufferBuilder builder, StringOffset localGameServerStartPortOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, localGameServerStartPortOffset.Value, 0);
	}

	public static void AddLocalGameServerNode(FlatBufferBuilder builder, StringOffset localGameServerNodeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, localGameServerNodeOffset.Value, 0);
	}

	public static void AddTsEditorServicePort(FlatBufferBuilder builder, StringOffset tsEditorServicePortOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tsEditorServicePortOffset.Value, 0);
	}

	public static void AddIgnoreStartupCheck(FlatBufferBuilder builder, StringOffset ignoreStartupCheckOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, ignoreStartupCheckOffset.Value, 0);
	}

	public static void AddDisablePopEditorSaviorOnError(FlatBufferBuilder builder, StringOffset disablePopEditorSaviorOnErrorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, disablePopEditorSaviorOnErrorOffset.Value, 0);
	}

	public static void AddDisableAutoStartServer(FlatBufferBuilder builder, StringOffset disableAutoStartServerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, disableAutoStartServerOffset.Value, 0);
	}

	public static void AddUseTemp(FlatBufferBuilder builder, StringOffset useTempOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, useTempOffset.Value, 0);
	}

	public static void AddPipelineServerLogStamp(FlatBufferBuilder builder, StringOffset pipelineServerLogStampOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, pipelineServerLogStampOffset.Value, 0);
	}

	public static Offset<IEditorArgConfig> EndIEditorArgConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorArgConfig>(builder.EndTable());
	}

	public IEditorArgConfigT UnPack()
	{
		IEditorArgConfigT editorArgConfigT = new IEditorArgConfigT();
		UnPackTo(editorArgConfigT);
		return editorArgConfigT;
	}

	public void UnPackTo(IEditorArgConfigT _o)
	{
		_o.ExecCmds = ExecCmds;
		_o.LocalGameServerStartPort = LocalGameServerStartPort;
		_o.LocalGameServerNode = LocalGameServerNode;
		_o.TsEditorServicePort = TsEditorServicePort;
		_o.IgnoreStartupCheck = IgnoreStartupCheck;
		_o.DisablePopEditorSaviorOnError = DisablePopEditorSaviorOnError;
		_o.DisableAutoStartServer = DisableAutoStartServer;
		_o.UseTemp = UseTemp;
		_o.PipelineServerLogStamp = PipelineServerLogStamp;
	}

	public static Offset<IEditorArgConfig> Pack(FlatBufferBuilder builder, IEditorArgConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset execCmdsOffset = ((_o.ExecCmds == null) ? default(StringOffset) : builder.CreateString(_o.ExecCmds));
		StringOffset localGameServerStartPortOffset = ((_o.LocalGameServerStartPort == null) ? default(StringOffset) : builder.CreateString(_o.LocalGameServerStartPort));
		StringOffset localGameServerNodeOffset = ((_o.LocalGameServerNode == null) ? default(StringOffset) : builder.CreateString(_o.LocalGameServerNode));
		StringOffset tsEditorServicePortOffset = ((_o.TsEditorServicePort == null) ? default(StringOffset) : builder.CreateString(_o.TsEditorServicePort));
		StringOffset ignoreStartupCheckOffset = ((_o.IgnoreStartupCheck == null) ? default(StringOffset) : builder.CreateString(_o.IgnoreStartupCheck));
		StringOffset disablePopEditorSaviorOnErrorOffset = ((_o.DisablePopEditorSaviorOnError == null) ? default(StringOffset) : builder.CreateString(_o.DisablePopEditorSaviorOnError));
		StringOffset disableAutoStartServerOffset = ((_o.DisableAutoStartServer == null) ? default(StringOffset) : builder.CreateString(_o.DisableAutoStartServer));
		StringOffset useTempOffset = ((_o.UseTemp == null) ? default(StringOffset) : builder.CreateString(_o.UseTemp));
		StringOffset pipelineServerLogStampOffset = ((_o.PipelineServerLogStamp == null) ? default(StringOffset) : builder.CreateString(_o.PipelineServerLogStamp));
		return CreateIEditorArgConfig(builder, execCmdsOffset, localGameServerStartPortOffset, localGameServerNodeOffset, tsEditorServicePortOffset, ignoreStartupCheckOffset, disablePopEditorSaviorOnErrorOffset, disableAutoStartServerOffset, useTempOffset, pipelineServerLogStampOffset);
	}
}
