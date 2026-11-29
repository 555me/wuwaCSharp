using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IUgsSyncData : IFlatbufferObject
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

	public string StreamName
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

	public int CurrentChangeNumber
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

	public string LastSyncTime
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

	public int Timestamp
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IUgsSyncData GetRootAsIUgsSyncData(ByteBuffer _bb)
	{
		return GetRootAsIUgsSyncData(_bb, default);
	}

	public static IUgsSyncData GetRootAsIUgsSyncData(ByteBuffer _bb, IUgsSyncData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUgsSyncData __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetStreamNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStreamNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetLastSyncTimeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetLastSyncTimeArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IUgsSyncData> CreateIUgsSyncData(FlatBufferBuilder builder, EP4SyncMethodType Type = EP4SyncMethodType.EditorSavior, StringOffset ClientNameOffset = default(StringOffset), StringOffset StreamNameOffset = default(StringOffset), int CurrentChangeNumber = 0, StringOffset LastSyncTimeOffset = default(StringOffset), int Timestamp = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTimestamp(builder, Timestamp);
		AddLastSyncTime(builder, LastSyncTimeOffset);
		AddCurrentChangeNumber(builder, CurrentChangeNumber);
		AddStreamName(builder, StreamNameOffset);
		AddClientName(builder, ClientNameOffset);
		AddType(builder, Type);
		return EndIUgsSyncData(builder);
	}

	public static void StartIUgsSyncData(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddStreamName(FlatBufferBuilder builder, StringOffset streamNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, streamNameOffset.Value, 0);
	}

	public static void AddCurrentChangeNumber(FlatBufferBuilder builder, int currentChangeNumber)
	{
		builder.AddInt(3, currentChangeNumber, 0);
	}

	public static void AddLastSyncTime(FlatBufferBuilder builder, StringOffset lastSyncTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, lastSyncTimeOffset.Value, 0);
	}

	public static void AddTimestamp(FlatBufferBuilder builder, int timestamp)
	{
		builder.AddInt(5, timestamp, 0);
	}

	public static Offset<IUgsSyncData> EndIUgsSyncData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUgsSyncData>(builder.EndTable());
	}

	public IUgsSyncDataT UnPack()
	{
		IUgsSyncDataT ugsSyncDataT = new IUgsSyncDataT();
		UnPackTo(ugsSyncDataT);
		return ugsSyncDataT;
	}

	public void UnPackTo(IUgsSyncDataT _o)
	{
		_o.Type = Type;
		_o.ClientName = ClientName;
		_o.StreamName = StreamName;
		_o.CurrentChangeNumber = CurrentChangeNumber;
		_o.LastSyncTime = LastSyncTime;
		_o.Timestamp = Timestamp;
	}

	public static Offset<IUgsSyncData> Pack(FlatBufferBuilder builder, IUgsSyncDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset clientNameOffset = ((_o.ClientName == null) ? default(StringOffset) : builder.CreateString(_o.ClientName));
		StringOffset streamNameOffset = ((_o.StreamName == null) ? default(StringOffset) : builder.CreateString(_o.StreamName));
		StringOffset lastSyncTimeOffset = ((_o.LastSyncTime == null) ? default(StringOffset) : builder.CreateString(_o.LastSyncTime));
		return CreateIUgsSyncData(builder, _o.Type, clientNameOffset, streamNameOffset, _o.CurrentChangeNumber, lastSyncTimeOffset, _o.Timestamp);
	}
}
