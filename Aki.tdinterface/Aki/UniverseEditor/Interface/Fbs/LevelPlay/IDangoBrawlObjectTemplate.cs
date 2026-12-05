using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDangoBrawlObjectTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EDangoBrawlObjectType SubType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDangoBrawlObjectType.Bag;
			}
			return (EDangoBrawlObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataId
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

	public IVector2? LinkCenterOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ShapeCellsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int StarCellsLength
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static IDangoBrawlObjectTemplate GetRootAsIDangoBrawlObjectTemplate(ByteBuffer _bb)
	{
		return GetRootAsIDangoBrawlObjectTemplate(_bb, default);
	}

	public static IDangoBrawlObjectTemplate GetRootAsIDangoBrawlObjectTemplate(ByteBuffer _bb, IDangoBrawlObjectTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoBrawlObjectTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IIntVector2? ShapeCells(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IIntVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IIntVector2? StarCells(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IIntVector2).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDangoBrawlObjectTemplate> CreateIDangoBrawlObjectTemplate(FlatBufferBuilder builder, int Id = 0, EDangoBrawlObjectType SubType = EDangoBrawlObjectType.Bag, int DataId = 0, Offset<IVector2> LinkCenterOffsetOffset = default(Offset<IVector2>), VectorOffset ShapeCellsOffset = default(VectorOffset), VectorOffset StarCellsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddStarCells(builder, StarCellsOffset);
		AddShapeCells(builder, ShapeCellsOffset);
		AddLinkCenterOffset(builder, LinkCenterOffsetOffset);
		AddDataId(builder, DataId);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddSubType(builder, SubType);
		return EndIDangoBrawlObjectTemplate(builder);
	}

	public static void StartIDangoBrawlObjectTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddSubType(FlatBufferBuilder builder, EDangoBrawlObjectType subType)
	{
		builder.AddByte(1, (byte)subType, (byte)0);
	}

	public static void AddDataId(FlatBufferBuilder builder, int dataId)
	{
		builder.AddInt(2, dataId, 0);
	}

	public static void AddLinkCenterOffset(FlatBufferBuilder builder, Offset<IVector2> linkCenterOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, linkCenterOffsetOffset.Value, 0);
	}

	public static void AddShapeCells(FlatBufferBuilder builder, VectorOffset shapeCellsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, shapeCellsOffset.Value, 0);
	}

	public static VectorOffset CreateShapeCellsVector(FlatBufferBuilder builder, Offset<IIntVector2>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShapeCellsVectorBlock(FlatBufferBuilder builder, Offset<IIntVector2>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IIntVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShapeCellsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IIntVector2>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IIntVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShapeCellsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IIntVector2>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShapeCellsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddStarCells(FlatBufferBuilder builder, VectorOffset starCellsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, starCellsOffset.Value, 0);
	}

	public static VectorOffset CreateStarCellsVector(FlatBufferBuilder builder, Offset<IIntVector2>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStarCellsVectorBlock(FlatBufferBuilder builder, Offset<IIntVector2>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IIntVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStarCellsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IIntVector2>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IIntVector2>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStarCellsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IIntVector2>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStarCellsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IDangoBrawlObjectTemplate> EndIDangoBrawlObjectTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoBrawlObjectTemplate>(builder.EndTable());
	}

	public IDangoBrawlObjectTemplateT UnPack()
	{
		IDangoBrawlObjectTemplateT dangoBrawlObjectTemplateT = new IDangoBrawlObjectTemplateT();
		UnPackTo(dangoBrawlObjectTemplateT);
		return dangoBrawlObjectTemplateT;
	}

	public void UnPackTo(IDangoBrawlObjectTemplateT _o)
	{
		_o.Id = Id;
		_o.SubType = SubType;
		_o.DataId = DataId;
		_o.LinkCenterOffset = (LinkCenterOffset.HasValue ? LinkCenterOffset.Value.UnPack() : null);
		_o.ShapeCells = new List<IIntVector2T>();
		for (int i = 0; i < ShapeCellsLength; i++)
		{
			_o.ShapeCells.Add(ShapeCells(i).HasValue ? ShapeCells(i).Value.UnPack() : null);
		}
		_o.StarCells = new List<IIntVector2T>();
		for (int j = 0; j < StarCellsLength; j++)
		{
			_o.StarCells.Add(StarCells(j).HasValue ? StarCells(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDangoBrawlObjectTemplate> Pack(FlatBufferBuilder builder, IDangoBrawlObjectTemplateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> linkCenterOffsetOffset = ((_o.LinkCenterOffset == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.LinkCenterOffset));
		VectorOffset shapeCellsOffset = default;
		if (_o.ShapeCells != null)
		{
			Offset<IIntVector2>[] array = new Offset<IIntVector2>[_o.ShapeCells.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IIntVector2.Pack(builder, _o.ShapeCells[i]);
			}
			shapeCellsOffset = CreateShapeCellsVector(builder, array);
		}
		VectorOffset starCellsOffset = default;
		if (_o.StarCells != null)
		{
			Offset<IIntVector2>[] array2 = new Offset<IIntVector2>[_o.StarCells.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IIntVector2.Pack(builder, _o.StarCells[j]);
			}
			starCellsOffset = CreateStarCellsVector(builder, array2);
		}
		return CreateIDangoBrawlObjectTemplate(builder, _o.Id, _o.SubType, _o.DataId, linkCenterOffsetOffset, shapeCellsOffset, starCellsOffset, _o.NullMask);
	}
}
