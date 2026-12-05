using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IOccupationConfig : IFlatbufferObject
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

	public EOccupationType OccupationType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EOccupationType.Npc;
			}
			return (EOccupationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string NameStringKey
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

	public string Name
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

	public TOccupationData OccupationDataType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TOccupationData.NONE;
			}
			return (TOccupationData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOccupationConfig GetRootAsIOccupationConfig(ByteBuffer _bb)
	{
		return GetRootAsIOccupationConfig(_bb, default);
	}

	public static IOccupationConfig GetRootAsIOccupationConfig(ByteBuffer _bb, IOccupationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOccupationConfig __assign(int _i, ByteBuffer _bb)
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
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetNameStringKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public TTable? OccupationData<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAreaOccupationData OccupationDataAsIAreaOccupationData()
	{
		return this.OccupationData<IAreaOccupationData>().Value;
	}

	public IClosedSegmentOccupationData OccupationDataAsIClosedSegmentOccupationData()
	{
		return this.OccupationData<IClosedSegmentOccupationData>().Value;
	}

	public INpcOccupationData OccupationDataAsINpcOccupationData()
	{
		return this.OccupationData<INpcOccupationData>().Value;
	}

	public IScreenResourceOccupationData OccupationDataAsIScreenResourceOccupationData()
	{
		return this.OccupationData<IScreenResourceOccupationData>().Value;
	}

	public ISeasonRotationOccupationData OccupationDataAsISeasonRotationOccupationData()
	{
		return this.OccupationData<ISeasonRotationOccupationData>().Value;
	}

	public ISilentAreaOccupationData OccupationDataAsISilentAreaOccupationData()
	{
		return this.OccupationData<ISilentAreaOccupationData>().Value;
	}

	public ITimeOccupationData OccupationDataAsITimeOccupationData()
	{
		return this.OccupationData<ITimeOccupationData>().Value;
	}

	public static Offset<IOccupationConfig> CreateIOccupationConfig(FlatBufferBuilder builder, StringOffset IdOffset = default(StringOffset), EOccupationType OccupationType = EOccupationType.Npc, StringOffset NameStringKeyOffset = default(StringOffset), StringOffset NameOffset = default(StringOffset), TOccupationData OccupationData_type = TOccupationData.NONE, int OccupationDataOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddOccupationData(builder, OccupationDataOffset);
		AddName(builder, NameOffset);
		AddNameStringKey(builder, NameStringKeyOffset);
		AddId(builder, IdOffset);
		AddOccupationDataType(builder, OccupationData_type);
		AddOccupationType(builder, OccupationType);
		return EndIOccupationConfig(builder);
	}

	public static void StartIOccupationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, idOffset.Value, 0);
	}

	public static void AddOccupationType(FlatBufferBuilder builder, EOccupationType occupationType)
	{
		builder.AddByte(1, (byte)occupationType, (byte)0);
	}

	public static void AddNameStringKey(FlatBufferBuilder builder, StringOffset nameStringKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, nameStringKeyOffset.Value, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, nameOffset.Value, 0);
	}

	public static void AddOccupationDataType(FlatBufferBuilder builder, TOccupationData occupationDataType)
	{
		builder.AddByte(4, (byte)occupationDataType, (byte)0);
	}

	public static void AddOccupationData(FlatBufferBuilder builder, int occupationDataOffset)
	{
		builder.AddOffset(5, occupationDataOffset, 0);
	}

	public static Offset<IOccupationConfig> EndIOccupationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOccupationConfig>(builder.EndTable());
	}

	public IOccupationConfigT UnPack()
	{
		IOccupationConfigT occupationConfigT = new IOccupationConfigT();
		UnPackTo(occupationConfigT);
		return occupationConfigT;
	}

	public void UnPackTo(IOccupationConfigT _o)
	{
		_o.Id = Id;
		_o.OccupationType = OccupationType;
		_o.NameStringKey = NameStringKey;
		_o.Name = Name;
		_o.OccupationData = new TOccupationDataUnion();
		_o.OccupationData.Type = OccupationDataType;
		switch (OccupationDataType)
		{
		case TOccupationData.IAreaOccupationData:
			_o.OccupationData.Value = (this.OccupationData<IAreaOccupationData>().HasValue ? this.OccupationData<IAreaOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.IClosedSegmentOccupationData:
			_o.OccupationData.Value = (this.OccupationData<IClosedSegmentOccupationData>().HasValue ? this.OccupationData<IClosedSegmentOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.INpcOccupationData:
			_o.OccupationData.Value = (this.OccupationData<INpcOccupationData>().HasValue ? this.OccupationData<INpcOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.IScreenResourceOccupationData:
			_o.OccupationData.Value = (this.OccupationData<IScreenResourceOccupationData>().HasValue ? this.OccupationData<IScreenResourceOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.ISeasonRotationOccupationData:
			_o.OccupationData.Value = (this.OccupationData<ISeasonRotationOccupationData>().HasValue ? this.OccupationData<ISeasonRotationOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.ISilentAreaOccupationData:
			_o.OccupationData.Value = (this.OccupationData<ISilentAreaOccupationData>().HasValue ? this.OccupationData<ISilentAreaOccupationData>().Value.UnPack() : null);
			break;
		case TOccupationData.ITimeOccupationData:
			_o.OccupationData.Value = (this.OccupationData<ITimeOccupationData>().HasValue ? this.OccupationData<ITimeOccupationData>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOccupationConfig> Pack(FlatBufferBuilder builder, IOccupationConfigT _o)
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
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		StringOffset nameStringKeyOffset = ((_o.NameStringKey == null) ? default(StringOffset) : builder.CreateString(_o.NameStringKey));
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		TOccupationData occupationData_type = ((_o.OccupationData != null) ? _o.OccupationData.Type : TOccupationData.NONE);
		int occupationDataOffset = ((_o.OccupationData != null) ? TOccupationDataUnion.Pack(builder, _o.OccupationData) : 0);
		return CreateIOccupationConfig(builder, idOffset, _o.OccupationType, nameStringKeyOffset, nameOffset, occupationData_type, occupationDataOffset);
	}
}
