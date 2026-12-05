using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct ILevelCustomPrimitiveData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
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

	public int EntitiesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelCustomPrimitiveData GetRootAsILevelCustomPrimitiveData(ByteBuffer _bb)
	{
		return GetRootAsILevelCustomPrimitiveData(_bb, default);
	}

	public static ILevelCustomPrimitiveData GetRootAsILevelCustomPrimitiveData(ByteBuffer _bb, ILevelCustomPrimitiveData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelCustomPrimitiveData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityCustomPrimitiveData? Entities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityCustomPrimitiveData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelCustomPrimitiveData> CreateILevelCustomPrimitiveData(FlatBufferBuilder builder, int LevelId = 0, VectorOffset EntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntities(builder, EntitiesOffset);
		AddLevelId(builder, LevelId);
		return EndILevelCustomPrimitiveData(builder);
	}

	public static void StartILevelCustomPrimitiveData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, Offset<IEntityCustomPrimitiveData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, Offset<IEntityCustomPrimitiveData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityCustomPrimitiveData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityCustomPrimitiveData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityCustomPrimitiveData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityCustomPrimitiveData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelCustomPrimitiveData> EndILevelCustomPrimitiveData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelCustomPrimitiveData>(builder.EndTable());
	}

	public ILevelCustomPrimitiveDataT UnPack()
	{
		ILevelCustomPrimitiveDataT levelCustomPrimitiveDataT = new ILevelCustomPrimitiveDataT();
		UnPackTo(levelCustomPrimitiveDataT);
		return levelCustomPrimitiveDataT;
	}

	public void UnPackTo(ILevelCustomPrimitiveDataT _o)
	{
		_o.LevelId = LevelId;
		_o.Entities = new List<IEntityCustomPrimitiveDataT>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i).HasValue ? Entities(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelCustomPrimitiveData> Pack(FlatBufferBuilder builder, ILevelCustomPrimitiveDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			Offset<IEntityCustomPrimitiveData>[] array = new Offset<IEntityCustomPrimitiveData>[_o.Entities.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityCustomPrimitiveData.Pack(builder, _o.Entities[i]);
			}
			entitiesOffset = CreateEntitiesVector(builder, array);
		}
		return CreateILevelCustomPrimitiveData(builder, _o.LevelId, entitiesOffset);
	}
}
