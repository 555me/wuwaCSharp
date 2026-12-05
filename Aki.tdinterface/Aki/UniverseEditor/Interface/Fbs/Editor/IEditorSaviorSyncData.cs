using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorSaviorSyncData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EP4SyncMethodType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EP4SyncMethodType.EditorSavior;
			}
			return (EP4SyncMethodType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ClientName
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

	public string ClientRoot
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

	public int ChangeNum
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Timestamp
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IEditorSaviorSyncData GetRootAsIEditorSaviorSyncData(ByteBuffer _bb)
	{
		return GetRootAsIEditorSaviorSyncData(_bb, default);
	}

	public static IEditorSaviorSyncData GetRootAsIEditorSaviorSyncData(ByteBuffer _bb, IEditorSaviorSyncData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorSaviorSyncData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetClientNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetClientNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetClientRootBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetClientRootArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IEditorSaviorSyncData> CreateIEditorSaviorSyncData(FlatBufferBuilder builder, EP4SyncMethodType Type = EP4SyncMethodType.EditorSavior, StringOffset ClientNameOffset = default(StringOffset), StringOffset ClientRootOffset = default(StringOffset), int ChangeNum = 0, int Timestamp = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTimestamp(builder, Timestamp);
		AddChangeNum(builder, ChangeNum);
		AddClientRoot(builder, ClientRootOffset);
		AddClientName(builder, ClientNameOffset);
		AddType(builder, Type);
		return EndIEditorSaviorSyncData(builder);
	}

	public static void StartIEditorSaviorSyncData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EP4SyncMethodType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddClientName(FlatBufferBuilder builder, StringOffset clientNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, clientNameOffset.Value, 0);
	}

	public static void AddClientRoot(FlatBufferBuilder builder, StringOffset clientRootOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, clientRootOffset.Value, 0);
	}

	public static void AddChangeNum(FlatBufferBuilder builder, int changeNum)
	{
		builder.AddInt(3, changeNum, 0);
	}

	public static void AddTimestamp(FlatBufferBuilder builder, int timestamp)
	{
		builder.AddInt(4, timestamp, 0);
	}

	public static Offset<IEditorSaviorSyncData> EndIEditorSaviorSyncData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorSaviorSyncData>(builder.EndTable());
	}

	public IEditorSaviorSyncDataT UnPack()
	{
		IEditorSaviorSyncDataT editorSaviorSyncDataT = new IEditorSaviorSyncDataT();
		UnPackTo(editorSaviorSyncDataT);
		return editorSaviorSyncDataT;
	}

	public void UnPackTo(IEditorSaviorSyncDataT _o)
	{
		_o.Type = Type;
		_o.ClientName = ClientName;
		_o.ClientRoot = ClientRoot;
		_o.ChangeNum = ChangeNum;
		_o.Timestamp = Timestamp;
	}

	public static Offset<IEditorSaviorSyncData> Pack(FlatBufferBuilder builder, IEditorSaviorSyncDataT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset clientNameOffset = ((_o.ClientName == null) ? default(StringOffset) : builder.CreateString(_o.ClientName));
		StringOffset clientRootOffset = ((_o.ClientRoot == null) ? default(StringOffset) : builder.CreateString(_o.ClientRoot));
		return CreateIEditorSaviorSyncData(builder, _o.Type, clientNameOffset, clientRootOffset, _o.ChangeNum, _o.Timestamp);
	}
}
