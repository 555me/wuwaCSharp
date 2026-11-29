using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct ISilentAreaOccupationData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOccupationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOccupationType.Npc;
			}
			return (EOccupationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelPlayIdsLength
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

	public int AssociatedEntitiesLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISilentAreaOccupationData GetRootAsISilentAreaOccupationData(ByteBuffer _bb)
	{
		return GetRootAsISilentAreaOccupationData(_bb, default);
	}

	public static ISilentAreaOccupationData GetRootAsISilentAreaOccupationData(ByteBuffer _bb, ISilentAreaOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISilentAreaOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelPlayIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelPlayIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLevelPlayIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int AssociatedEntities(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAssociatedEntitiesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetAssociatedEntitiesArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<ISilentAreaOccupationData> CreateISilentAreaOccupationData(FlatBufferBuilder builder, EOccupationType Type = EOccupationType.Npc, VectorOffset LevelPlayIdsOffset = default(VectorOffset), VectorOffset AssociatedEntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAssociatedEntities(builder, AssociatedEntitiesOffset);
		AddLevelPlayIds(builder, LevelPlayIdsOffset);
		AddType(builder, Type);
		return EndISilentAreaOccupationData(builder);
	}

	public static void StartISilentAreaOccupationData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EOccupationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayIds(FlatBufferBuilder builder, VectorOffset levelPlayIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelPlayIdsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlayIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlayIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAssociatedEntities(FlatBufferBuilder builder, VectorOffset associatedEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, associatedEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateAssociatedEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssociatedEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAssociatedEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISilentAreaOccupationData> EndISilentAreaOccupationData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISilentAreaOccupationData>(builder.EndTable());
	}

	public ISilentAreaOccupationDataT UnPack()
	{
		ISilentAreaOccupationDataT silentAreaOccupationDataT = new ISilentAreaOccupationDataT();
		UnPackTo(silentAreaOccupationDataT);
		return silentAreaOccupationDataT;
	}

	public void UnPackTo(ISilentAreaOccupationDataT _o)
	{
		_o.Type = Type;
		_o.LevelPlayIds = new List<int>();
		for (int i = 0; i < LevelPlayIdsLength; i++)
		{
			_o.LevelPlayIds.Add(LevelPlayIds(i));
		}
		_o.AssociatedEntities = new List<int>();
		for (int j = 0; j < AssociatedEntitiesLength; j++)
		{
			_o.AssociatedEntities.Add(AssociatedEntities(j));
		}
	}

	public static Offset<ISilentAreaOccupationData> Pack(FlatBufferBuilder builder, ISilentAreaOccupationDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset levelPlayIdsOffset = default;
		if (_o.LevelPlayIds != null)
		{
			int[] data = _o.LevelPlayIds.ToArray();
			levelPlayIdsOffset = CreateLevelPlayIdsVector(builder, data);
		}
		VectorOffset associatedEntitiesOffset = default;
		if (_o.AssociatedEntities != null)
		{
			int[] data2 = _o.AssociatedEntities.ToArray();
			associatedEntitiesOffset = CreateAssociatedEntitiesVector(builder, data2);
		}
		return CreateISilentAreaOccupationData(builder, _o.Type, levelPlayIdsOffset, associatedEntitiesOffset);
	}
}
