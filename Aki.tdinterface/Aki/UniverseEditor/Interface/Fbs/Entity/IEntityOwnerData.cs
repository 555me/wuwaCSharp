using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityOwnerData : IFlatbufferObject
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

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OwnerTypeLength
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

	public int OwnerLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityOwnerData GetRootAsIEntityOwnerData(ByteBuffer _bb)
	{
		return GetRootAsIEntityOwnerData(_bb, default);
	}

	public static IEntityOwnerData GetRootAsIEntityOwnerData(ByteBuffer _bb, IEntityOwnerData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityOwnerData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TEntityOwner OwnerType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TEntityOwner.NONE;
		}
		return (TEntityOwner)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TEntityOwner> GetOwnerTypeBytes()
	{
		return __p.__vector_as_span<TEntityOwner>(8, 1);
	}

	public TEntityOwner[] GetOwnerTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TEntityOwner[] array = new TEntityOwner[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TEntityOwner)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Owner<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IEntityOwnerData> CreateIEntityOwnerData(FlatBufferBuilder builder, int LevelId = 0, int EntityId = 0, VectorOffset Owner_typeOffset = default(VectorOffset), VectorOffset OwnerOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOwner(builder, OwnerOffset);
		AddOwnerType(builder, Owner_typeOffset);
		AddEntityId(builder, EntityId);
		AddLevelId(builder, LevelId);
		return EndIEntityOwnerData(builder);
	}

	public static void StartIEntityOwnerData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddOwnerType(FlatBufferBuilder builder, VectorOffset ownerTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, ownerTypeOffset.Value, 0);
	}

	public static VectorOffset CreateOwnerTypeVector(FlatBufferBuilder builder, TEntityOwner[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerTypeVectorBlock(FlatBufferBuilder builder, TEntityOwner[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TEntityOwner>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TEntityOwner> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TEntityOwner>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TEntityOwner>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOwnerTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddOwner(FlatBufferBuilder builder, VectorOffset ownerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, ownerOffset.Value, 0);
	}

	public static VectorOffset CreateOwnerVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOwnerVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOwnerVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityOwnerData> EndIEntityOwnerData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityOwnerData>(builder.EndTable());
	}

	public IEntityOwnerDataT UnPack()
	{
		IEntityOwnerDataT entityOwnerDataT = new IEntityOwnerDataT();
		UnPackTo(entityOwnerDataT);
		return entityOwnerDataT;
	}

	public void UnPackTo(IEntityOwnerDataT _o)
	{
		_o.LevelId = LevelId;
		_o.EntityId = EntityId;
		_o.Owner = new List<TEntityOwnerUnion>();
		for (int i = 0; i < OwnerLength; i++)
		{
			TEntityOwnerUnion tEntityOwnerUnion = new TEntityOwnerUnion();
			tEntityOwnerUnion.Type = OwnerType(i);
			switch (OwnerType(i))
			{
			case TEntityOwner.IEntityOwnerEntity:
				tEntityOwnerUnion.Value = (this.Owner<IEntityOwnerEntity>(i).HasValue ? this.Owner<IEntityOwnerEntity>(i).Value.UnPack() : null);
				break;
			case TEntityOwner.IEntityOwnerLevelPlay:
				tEntityOwnerUnion.Value = (this.Owner<IEntityOwnerLevelPlay>(i).HasValue ? this.Owner<IEntityOwnerLevelPlay>(i).Value.UnPack() : null);
				break;
			case TEntityOwner.IEntityOwnerQuest:
				tEntityOwnerUnion.Value = (this.Owner<IEntityOwnerQuest>(i).HasValue ? this.Owner<IEntityOwnerQuest>(i).Value.UnPack() : null);
				break;
			}
			_o.Owner.Add(tEntityOwnerUnion);
		}
	}

	public static Offset<IEntityOwnerData> Pack(FlatBufferBuilder builder, IEntityOwnerDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset owner_typeOffset = default;
		if (_o.Owner != null)
		{
			TEntityOwner[] array = new TEntityOwner[_o.Owner.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Owner[i].Type;
			}
			owner_typeOffset = CreateOwnerTypeVector(builder, array);
		}
		VectorOffset ownerOffset = default;
		if (_o.Owner != null)
		{
			int[] array2 = new int[_o.Owner.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TEntityOwnerUnion.Pack(builder, _o.Owner[j]);
			}
			ownerOffset = CreateOwnerVector(builder, array2);
		}
		return CreateIEntityOwnerData(builder, _o.LevelId, _o.EntityId, owner_typeOffset, ownerOffset);
	}
}
