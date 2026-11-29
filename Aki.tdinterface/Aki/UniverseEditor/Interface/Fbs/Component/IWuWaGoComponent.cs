using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TWuWaGoEntityData WuWaGoEntityType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TWuWaGoEntityData.NONE;
			}
			return (TWuWaGoEntityData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OpenAddClientTagsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IWuWaGoComponent GetRootAsIWuWaGoComponent(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoComponent(_bb, default);
	}

	public static IWuWaGoComponent GetRootAsIWuWaGoComponent(ByteBuffer _bb, IWuWaGoComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? WuWaGoEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWuWaGoBowTrap WuWaGoEntityAsIWuWaGoBowTrap()
	{
		return this.WuWaGoEntity<IWuWaGoBowTrap>().Value;
	}

	public IWuWaGoEndGrid WuWaGoEntityAsIWuWaGoEndGrid()
	{
		return this.WuWaGoEntity<IWuWaGoEndGrid>().Value;
	}

	public IWuWaGoGear WuWaGoEntityAsIWuWaGoGear()
	{
		return this.WuWaGoEntity<IWuWaGoGear>().Value;
	}

	public IWuWaGoLevelCenter WuWaGoEntityAsIWuWaGoLevelCenter()
	{
		return this.WuWaGoEntity<IWuWaGoLevelCenter>().Value;
	}

	public IWuWaGoMovableFloor WuWaGoEntityAsIWuWaGoMovableFloor()
	{
		return this.WuWaGoEntity<IWuWaGoMovableFloor>().Value;
	}

	public IWuWaGoPressureTrigger WuWaGoEntityAsIWuWaGoPressureTrigger()
	{
		return this.WuWaGoEntity<IWuWaGoPressureTrigger>().Value;
	}

	public IWuWaGoPullRod WuWaGoEntityAsIWuWaGoPullRod()
	{
		return this.WuWaGoEntity<IWuWaGoPullRod>().Value;
	}

	public IWuWaGoSaveGrid WuWaGoEntityAsIWuWaGoSaveGrid()
	{
		return this.WuWaGoEntity<IWuWaGoSaveGrid>().Value;
	}

	public IWuWaGoSpikeTrap WuWaGoEntityAsIWuWaGoSpikeTrap()
	{
		return this.WuWaGoEntity<IWuWaGoSpikeTrap>().Value;
	}

	public IWuWaGoStartGrid WuWaGoEntityAsIWuWaGoStartGrid()
	{
		return this.WuWaGoEntity<IWuWaGoStartGrid>().Value;
	}

	public int OpenAddClientTags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOpenAddClientTagsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetOpenAddClientTagsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IWuWaGoComponent> CreateIWuWaGoComponent(FlatBufferBuilder builder, bool Disabled = false, TWuWaGoEntityData WuWaGoEntity_type = TWuWaGoEntityData.NONE, int WuWaGoEntityOffset = 0, VectorOffset OpenAddClientTagsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOpenAddClientTags(builder, OpenAddClientTagsOffset);
		AddWuWaGoEntity(builder, WuWaGoEntityOffset);
		AddNullMask(builder, NullMask);
		AddWuWaGoEntityType(builder, WuWaGoEntity_type);
		AddDisabled(builder, Disabled);
		return EndIWuWaGoComponent(builder);
	}

	public static void StartIWuWaGoComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddWuWaGoEntityType(FlatBufferBuilder builder, TWuWaGoEntityData wuWaGoEntityType)
	{
		builder.AddByte(1, (byte)wuWaGoEntityType, (byte)0);
	}

	public static void AddWuWaGoEntity(FlatBufferBuilder builder, int wuWaGoEntityOffset)
	{
		builder.AddOffset(2, wuWaGoEntityOffset, 0);
	}

	public static void AddOpenAddClientTags(FlatBufferBuilder builder, VectorOffset openAddClientTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, openAddClientTagsOffset.Value, 0);
	}

	public static VectorOffset CreateOpenAddClientTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOpenAddClientTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOpenAddClientTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOpenAddClientTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOpenAddClientTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IWuWaGoComponent> EndIWuWaGoComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoComponent>(builder.EndTable());
	}

	public IWuWaGoComponentT UnPack()
	{
		IWuWaGoComponentT wuWaGoComponentT = new IWuWaGoComponentT();
		UnPackTo(wuWaGoComponentT);
		return wuWaGoComponentT;
	}

	public void UnPackTo(IWuWaGoComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.WuWaGoEntity = new TWuWaGoEntityDataUnion();
		_o.WuWaGoEntity.Type = WuWaGoEntityType;
		switch (WuWaGoEntityType)
		{
		case TWuWaGoEntityData.IWuWaGoBowTrap:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoBowTrap>().HasValue ? this.WuWaGoEntity<IWuWaGoBowTrap>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoEndGrid:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoEndGrid>().HasValue ? this.WuWaGoEntity<IWuWaGoEndGrid>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoGear:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoGear>().HasValue ? this.WuWaGoEntity<IWuWaGoGear>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoLevelCenter:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoLevelCenter>().HasValue ? this.WuWaGoEntity<IWuWaGoLevelCenter>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoMovableFloor:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoMovableFloor>().HasValue ? this.WuWaGoEntity<IWuWaGoMovableFloor>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoPressureTrigger:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoPressureTrigger>().HasValue ? this.WuWaGoEntity<IWuWaGoPressureTrigger>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoPullRod:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoPullRod>().HasValue ? this.WuWaGoEntity<IWuWaGoPullRod>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoSaveGrid:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoSaveGrid>().HasValue ? this.WuWaGoEntity<IWuWaGoSaveGrid>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoSpikeTrap:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoSpikeTrap>().HasValue ? this.WuWaGoEntity<IWuWaGoSpikeTrap>().Value.UnPack() : null);
			break;
		case TWuWaGoEntityData.IWuWaGoStartGrid:
			_o.WuWaGoEntity.Value = (this.WuWaGoEntity<IWuWaGoStartGrid>().HasValue ? this.WuWaGoEntity<IWuWaGoStartGrid>().Value.UnPack() : null);
			break;
		}
		_o.OpenAddClientTags = new List<int>();
		for (int i = 0; i < OpenAddClientTagsLength; i++)
		{
			_o.OpenAddClientTags.Add(OpenAddClientTags(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IWuWaGoComponent> Pack(FlatBufferBuilder builder, IWuWaGoComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TWuWaGoEntityData wuWaGoEntity_type = ((_o.WuWaGoEntity != null) ? _o.WuWaGoEntity.Type : TWuWaGoEntityData.NONE);
		int wuWaGoEntityOffset = ((_o.WuWaGoEntity != null) ? TWuWaGoEntityDataUnion.Pack(builder, _o.WuWaGoEntity) : 0);
		VectorOffset openAddClientTagsOffset = default;
		if (_o.OpenAddClientTags != null)
		{
			int[] data = _o.OpenAddClientTags.ToArray();
			openAddClientTagsOffset = CreateOpenAddClientTagsVector(builder, data);
		}
		return CreateIWuWaGoComponent(builder, _o.Disabled, wuWaGoEntity_type, wuWaGoEntityOffset, openAddClientTagsOffset, _o.NullMask);
	}
}
