using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IOccupationExportConfig : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOccupationExportConfig GetRootAsIOccupationExportConfig(ByteBuffer _bb)
	{
		return GetRootAsIOccupationExportConfig(_bb, default);
	}

	public static IOccupationExportConfig GetRootAsIOccupationExportConfig(ByteBuffer _bb, IOccupationExportConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOccupationExportConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IOccupationExportConfig> CreateIOccupationExportConfig(FlatBufferBuilder builder, StringOffset IdOffset = default(StringOffset), StringOffset NameStringKeyOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddName(builder, NameOffset);
		AddNameStringKey(builder, NameStringKeyOffset);
		AddId(builder, IdOffset);
		return EndIOccupationExportConfig(builder);
	}

	public static void StartIOccupationExportConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IOccupationExportConfig> EndIOccupationExportConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOccupationExportConfig>(builder.EndTable());
	}

	public IOccupationExportConfigT UnPack()
	{
		IOccupationExportConfigT occupationExportConfigT = new IOccupationExportConfigT();
		UnPackTo(occupationExportConfigT);
		return occupationExportConfigT;
	}

	public void UnPackTo(IOccupationExportConfigT _o)
	{
		_o.Id = Id;
		_o.NameStringKey = NameStringKey;
		_o.Name = Name;
	}

	public static Offset<IOccupationExportConfig> Pack(FlatBufferBuilder builder, IOccupationExportConfigT _o)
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		StringOffset nameStringKeyOffset = ((_o.NameStringKey == null) ? default(StringOffset) : builder.CreateString(_o.NameStringKey));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateIOccupationExportConfig(builder, idOffset, nameStringKeyOffset, nameOffset);
	}
}
