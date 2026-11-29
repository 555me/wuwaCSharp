using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomBatchPoolRefresh : IFlatbufferObject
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

	public bool IsRestartAfterAllBatchesFinished
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IRandomBatchPoolRefresh GetRootAsIRandomBatchPoolRefresh(ByteBuffer _bb)
	{
		return GetRootAsIRandomBatchPoolRefresh(_bb, default);
	}

	public static IRandomBatchPoolRefresh GetRootAsIRandomBatchPoolRefresh(ByteBuffer _bb, IRandomBatchPoolRefresh obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomBatchPoolRefresh __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IRandomBatchPoolRefresh> CreateIRandomBatchPoolRefresh(FlatBufferBuilder builder, EEntityBatchRefreshMode Type = EEntityBatchRefreshMode.SequenceBatch, VectorOffset EntityBatchesOffset = default(VectorOffset), bool IsRestartAfterAllBatchesFinished = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityBatches(builder, EntityBatchesOffset);
		AddNullMask(builder, NullMask);
		AddIsRestartAfterAllBatchesFinished(builder, IsRestartAfterAllBatchesFinished);
		AddType(builder, Type);
		return EndIRandomBatchPoolRefresh(builder);
	}

	public static void StartIRandomBatchPoolRefresh(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddIsRestartAfterAllBatchesFinished(FlatBufferBuilder builder, bool isRestartAfterAllBatchesFinished)
	{
		builder.AddBool(2, isRestartAfterAllBatchesFinished, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IRandomBatchPoolRefresh> EndIRandomBatchPoolRefresh(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomBatchPoolRefresh>(builder.EndTable());
	}

	public IRandomBatchPoolRefreshT UnPack()
	{
		IRandomBatchPoolRefreshT randomBatchPoolRefreshT = new IRandomBatchPoolRefreshT();
		UnPackTo(randomBatchPoolRefreshT);
		return randomBatchPoolRefreshT;
	}

	public void UnPackTo(IRandomBatchPoolRefreshT _o)
	{
		_o.Type = Type;
		_o.EntityBatches = new List<IEntityListBatchT>();
		for (int i = 0; i < EntityBatchesLength; i++)
		{
			_o.EntityBatches.Add(EntityBatches(i).HasValue ? EntityBatches(i).Value.UnPack() : null);
		}
		_o.IsRestartAfterAllBatchesFinished = IsRestartAfterAllBatchesFinished;
		_o.NullMask = NullMask;
	}

	public static Offset<IRandomBatchPoolRefresh> Pack(FlatBufferBuilder builder, IRandomBatchPoolRefreshT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIRandomBatchPoolRefresh(builder, _o.Type, entityBatchesOffset, _o.IsRestartAfterAllBatchesFinished, _o.NullMask);
	}
}
