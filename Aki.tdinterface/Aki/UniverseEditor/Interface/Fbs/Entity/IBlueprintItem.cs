using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IBlueprintItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntity EntityType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntity.CharacterEntity;
			}
			return (EEntity)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public string Name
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

	public EEntityLogic EntityLogic
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EEntityLogic.Item;
			}
			return (EEntityLogic)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ModelId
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

	public int HalfHeight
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

	public string MainType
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

	public string SubType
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

	public string Tags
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

	public int TrackHeight
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IBlueprintItem GetRootAsIBlueprintItem(ByteBuffer _bb)
	{
		return GetRootAsIBlueprintItem(_bb, default);
	}

	public static IBlueprintItem GetRootAsIBlueprintItem(ByteBuffer _bb, IBlueprintItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlueprintItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetMainTypeBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetMainTypeArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetSubTypeBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSubTypeArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetTagsBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTagsArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IBlueprintItem> CreateIBlueprintItem(FlatBufferBuilder builder, EEntity EntityType = EEntity.CharacterEntity, StringOffset NameOffset = default(StringOffset), EEntityLogic EntityLogic = EEntityLogic.Item, int ModelId = 0, int HalfHeight = 0, StringOffset MainTypeOffset = default(StringOffset), StringOffset SubTypeOffset = default(StringOffset), StringOffset TagsOffset = default(StringOffset), int TrackHeight = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddTrackHeight(builder, TrackHeight);
		AddTags(builder, TagsOffset);
		AddSubType(builder, SubTypeOffset);
		AddMainType(builder, MainTypeOffset);
		AddHalfHeight(builder, HalfHeight);
		AddModelId(builder, ModelId);
		AddName(builder, NameOffset);
		AddEntityType(builder, EntityType);
		AddEntityLogic(builder, EntityLogic);
		return EndIBlueprintItem(builder);
	}

	public static void StartIBlueprintItem(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddEntityType(FlatBufferBuilder builder, EEntity entityType)
	{
		builder.AddUshort(0, (ushort)entityType, (ushort)0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddEntityLogic(FlatBufferBuilder builder, EEntityLogic entityLogic)
	{
		builder.AddByte(2, (byte)entityLogic, (byte)0);
	}

	public static void AddModelId(FlatBufferBuilder builder, int modelId)
	{
		builder.AddInt(3, modelId, 0);
	}

	public static void AddHalfHeight(FlatBufferBuilder builder, int halfHeight)
	{
		builder.AddInt(4, halfHeight, 0);
	}

	public static void AddMainType(FlatBufferBuilder builder, StringOffset mainTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, mainTypeOffset.Value, 0);
	}

	public static void AddSubType(FlatBufferBuilder builder, StringOffset subTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, subTypeOffset.Value, 0);
	}

	public static void AddTags(FlatBufferBuilder builder, StringOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, tagsOffset.Value, 0);
	}

	public static void AddTrackHeight(FlatBufferBuilder builder, int trackHeight)
	{
		builder.AddInt(8, trackHeight, 0);
	}

	public static Offset<IBlueprintItem> EndIBlueprintItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlueprintItem>(builder.EndTable());
	}

	public IBlueprintItemT UnPack()
	{
		IBlueprintItemT blueprintItemT = new IBlueprintItemT();
		UnPackTo(blueprintItemT);
		return blueprintItemT;
	}

	public void UnPackTo(IBlueprintItemT _o)
	{
		_o.EntityType = EntityType;
		_o.Name = Name;
		_o.EntityLogic = EntityLogic;
		_o.ModelId = ModelId;
		_o.HalfHeight = HalfHeight;
		_o.MainType = MainType;
		_o.SubType = SubType;
		_o.Tags = Tags;
		_o.TrackHeight = TrackHeight;
	}

	public static Offset<IBlueprintItem> Pack(FlatBufferBuilder builder, IBlueprintItemT _o)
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
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset mainTypeOffset = ((_o.MainType == null) ? default(StringOffset) : builder.CreateString(_o.MainType));
		StringOffset subTypeOffset = ((_o.SubType == null) ? default(StringOffset) : builder.CreateString(_o.SubType));
		StringOffset tagsOffset = ((_o.Tags == null) ? default(StringOffset) : builder.CreateString(_o.Tags));
		return CreateIBlueprintItem(builder, _o.EntityType, nameOffset, _o.EntityLogic, _o.ModelId, _o.HalfHeight, mainTypeOffset, subTypeOffset, tagsOffset, _o.TrackHeight);
	}
}
