using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IP4SyncData : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IP4SyncData GetRootAsIP4SyncData(ByteBuffer _bb)
	{
		return GetRootAsIP4SyncData(_bb, default);
	}

	public static IP4SyncData GetRootAsIP4SyncData(ByteBuffer _bb, IP4SyncData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IP4SyncData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IP4SyncData> CreateIP4SyncData(FlatBufferBuilder builder, EP4SyncMethodType Type = EP4SyncMethodType.EditorSavior)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIP4SyncData(builder);
	}

	public static void StartIP4SyncData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EP4SyncMethodType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IP4SyncData> EndIP4SyncData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IP4SyncData>(builder.EndTable());
	}

	public IP4SyncDataT UnPack()
	{
		IP4SyncDataT iP4SyncDataT = new IP4SyncDataT();
		UnPackTo(iP4SyncDataT);
		return iP4SyncDataT;
	}

	public void UnPackTo(IP4SyncDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IP4SyncData> Pack(FlatBufferBuilder builder, IP4SyncDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIP4SyncData(builder, _o.Type);
	}
}
