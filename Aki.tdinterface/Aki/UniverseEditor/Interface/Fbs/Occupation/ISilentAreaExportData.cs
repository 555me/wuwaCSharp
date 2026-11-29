using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct ISilentAreaExportData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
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

	public string NameStringKey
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

	public string Name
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

	public ISilentAreaOccupationData? Data
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISilentAreaOccupationData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISilentAreaExportData GetRootAsISilentAreaExportData(ByteBuffer _bb)
	{
		return GetRootAsISilentAreaExportData(_bb, default);
	}

	public static ISilentAreaExportData GetRootAsISilentAreaExportData(ByteBuffer _bb, ISilentAreaExportData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISilentAreaExportData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetNameStringKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameStringKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ISilentAreaExportData> CreateISilentAreaExportData(FlatBufferBuilder builder, StringOffset IdOffset = default(StringOffset), StringOffset NameStringKeyOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset), Offset<ISilentAreaOccupationData> DataOffset = default(Offset<ISilentAreaOccupationData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddData(builder, DataOffset);
		AddName(builder, NameOffset);
		AddNameStringKey(builder, NameStringKeyOffset);
		AddId(builder, IdOffset);
		return EndISilentAreaExportData(builder);
	}

	public static void StartISilentAreaExportData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, idOffset.Value, 0);
	}

	public static void AddNameStringKey(FlatBufferBuilder builder, StringOffset nameStringKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameStringKeyOffset.Value, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, nameOffset.Value, 0);
	}

	public static void AddData(FlatBufferBuilder builder, Offset<ISilentAreaOccupationData> dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, dataOffset.Value, 0);
	}

	public static Offset<ISilentAreaExportData> EndISilentAreaExportData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISilentAreaExportData>(builder.EndTable());
	}

	public ISilentAreaExportDataT UnPack()
	{
		ISilentAreaExportDataT silentAreaExportDataT = new ISilentAreaExportDataT();
		UnPackTo(silentAreaExportDataT);
		return silentAreaExportDataT;
	}

	public void UnPackTo(ISilentAreaExportDataT _o)
	{
		_o.Id = Id;
		_o.NameStringKey = NameStringKey;
		_o.Name = Name;
		_o.Data = (Data.HasValue ? Data.Value.UnPack() : null);
	}

	public static Offset<ISilentAreaExportData> Pack(FlatBufferBuilder builder, ISilentAreaExportDataT _o)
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		StringOffset nameStringKeyOffset = ((_o.NameStringKey == null) ? default(StringOffset) : builder.CreateString(_o.NameStringKey));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		Offset<ISilentAreaOccupationData> dataOffset = ((_o.Data == null) ? default(Offset<ISilentAreaOccupationData>) : ISilentAreaOccupationData.Pack(builder, _o.Data));
		return CreateISilentAreaExportData(builder, idOffset, nameStringKeyOffset, nameOffset, dataOffset);
	}
}
