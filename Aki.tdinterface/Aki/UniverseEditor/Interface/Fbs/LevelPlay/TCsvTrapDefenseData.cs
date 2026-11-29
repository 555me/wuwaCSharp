using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct TCsvTrapDefenseData : IFlatbufferObject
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

	public int BatchesLength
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

	public static TCsvTrapDefenseData GetRootAsTCsvTrapDefenseData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTrapDefenseData(_bb, default);
	}

	public static TCsvTrapDefenseData GetRootAsTCsvTrapDefenseData(ByteBuffer _bb, TCsvTrapDefenseData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTrapDefenseData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITrapDefenseBatch? Batches(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITrapDefenseBatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<TCsvTrapDefenseData> CreateTCsvTrapDefenseData(FlatBufferBuilder builder, int Id = 0, VectorOffset BatchesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBatches(builder, BatchesOffset);
		AddId(builder, Id);
		return EndTCsvTrapDefenseData(builder);
	}

	public static void StartTCsvTrapDefenseData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddBatches(FlatBufferBuilder builder, VectorOffset batchesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, batchesOffset.Value, 0);
	}

	public static VectorOffset CreateBatchesVector(FlatBufferBuilder builder, Offset<ITrapDefenseBatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchesVectorBlock(FlatBufferBuilder builder, Offset<ITrapDefenseBatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITrapDefenseBatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITrapDefenseBatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITrapDefenseBatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITrapDefenseBatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBatchesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<TCsvTrapDefenseData> EndTCsvTrapDefenseData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvTrapDefenseData>(builder.EndTable());
	}

	public TCsvTrapDefenseDataT UnPack()
	{
		TCsvTrapDefenseDataT tCsvTrapDefenseDataT = new TCsvTrapDefenseDataT();
		UnPackTo(tCsvTrapDefenseDataT);
		return tCsvTrapDefenseDataT;
	}

	public void UnPackTo(TCsvTrapDefenseDataT _o)
	{
		_o.Id = Id;
		_o.Batches = new List<ITrapDefenseBatchT>();
		for (int i = 0; i < BatchesLength; i++)
		{
			_o.Batches.Add(Batches(i).HasValue ? Batches(i).Value.UnPack() : null);
		}
	}

	public static Offset<TCsvTrapDefenseData> Pack(FlatBufferBuilder builder, TCsvTrapDefenseDataT _o)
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
		VectorOffset batchesOffset = default;
		if (_o.Batches != null)
		{
			Offset<ITrapDefenseBatch>[] array = new Offset<ITrapDefenseBatch>[_o.Batches.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITrapDefenseBatch.Pack(builder, _o.Batches[i]);
			}
			batchesOffset = CreateBatchesVector(builder, array);
		}
		return CreateTCsvTrapDefenseData(builder, _o.Id, batchesOffset);
	}
}
