using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityBatchRefreshMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityBatchRefreshMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityBatchRefreshMode.SequenceBatch;
			}
			return (EEntityBatchRefreshMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityBatchesLength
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

	public static IEntityBatchRefreshMode GetRootAsIEntityBatchRefreshMode(ByteBuffer _bb)
	{
		return GetRootAsIEntityBatchRefreshMode(_bb, default);
	}

	public static IEntityBatchRefreshMode GetRootAsIEntityBatchRefreshMode(ByteBuffer _bb, IEntityBatchRefreshMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityBatchRefreshMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityListBatch? EntityBatches(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityListBatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityBatchRefreshMode> CreateIEntityBatchRefreshMode(FlatBufferBuilder builder, EEntityBatchRefreshMode Type = EEntityBatchRefreshMode.SequenceBatch, VectorOffset EntityBatchesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityBatches(builder, EntityBatchesOffset);
		AddType(builder, Type);
		return EndIEntityBatchRefreshMode(builder);
	}

	public static void StartIEntityBatchRefreshMode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityBatchRefreshMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityBatches(FlatBufferBuilder builder, VectorOffset entityBatchesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityBatchesOffset.Value, 0);
	}

	public static VectorOffset CreateEntityBatchesVector(FlatBufferBuilder builder, Offset<IEntityListBatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBatchesVectorBlock(FlatBufferBuilder builder, Offset<IEntityListBatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityListBatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBatchesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityListBatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityListBatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBatchesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityListBatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityBatchesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityBatchRefreshMode> EndIEntityBatchRefreshMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityBatchRefreshMode>(builder.EndTable());
	}

	public IEntityBatchRefreshModeT UnPack()
	{
		IEntityBatchRefreshModeT entityBatchRefreshModeT = new IEntityBatchRefreshModeT();
		UnPackTo(entityBatchRefreshModeT);
		return entityBatchRefreshModeT;
	}

	public void UnPackTo(IEntityBatchRefreshModeT _o)
	{
		_o.Type = Type;
		_o.EntityBatches = new List<IEntityListBatchT>();
		for (int i = 0; i < EntityBatchesLength; i++)
		{
			_o.EntityBatches.Add(EntityBatches(i).HasValue ? EntityBatches(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityBatchRefreshMode> Pack(FlatBufferBuilder builder, IEntityBatchRefreshModeT _o)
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
		VectorOffset entityBatchesOffset = default;
		if (_o.EntityBatches != null)
		{
			Offset<IEntityListBatch>[] array = new Offset<IEntityListBatch>[_o.EntityBatches.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityListBatch.Pack(builder, _o.EntityBatches[i]);
			}
			entityBatchesOffset = CreateEntityBatchesVector(builder, array);
		}
		return CreateIEntityBatchRefreshMode(builder, _o.Type, entityBatchesOffset);
	}
}
