using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBatchBulletItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Time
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

	public int CasterListLength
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

	public static IBatchBulletItem GetRootAsIBatchBulletItem(ByteBuffer _bb)
	{
		return GetRootAsIBatchBulletItem(_bb, default);
	}

	public static IBatchBulletItem GetRootAsIBatchBulletItem(ByteBuffer _bb, IBatchBulletItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBatchBulletItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBatchBulletCaster? CasterList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IBatchBulletCaster).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBatchBulletItem> CreateIBatchBulletItem(FlatBufferBuilder builder, int Time = 0, VectorOffset CasterListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCasterList(builder, CasterListOffset);
		AddTime(builder, Time);
		return EndIBatchBulletItem(builder);
	}

	public static void StartIBatchBulletItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(0, time, 0);
	}

	public static void AddCasterList(FlatBufferBuilder builder, VectorOffset casterListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, casterListOffset.Value, 0);
	}

	public static VectorOffset CreateCasterListVector(FlatBufferBuilder builder, Offset<IBatchBulletCaster>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCasterListVectorBlock(FlatBufferBuilder builder, Offset<IBatchBulletCaster>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IBatchBulletCaster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCasterListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IBatchBulletCaster>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IBatchBulletCaster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCasterListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IBatchBulletCaster>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCasterListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBatchBulletItem> EndIBatchBulletItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBatchBulletItem>(builder.EndTable());
	}

	public IBatchBulletItemT UnPack()
	{
		IBatchBulletItemT batchBulletItemT = new IBatchBulletItemT();
		UnPackTo(batchBulletItemT);
		return batchBulletItemT;
	}

	public void UnPackTo(IBatchBulletItemT _o)
	{
		_o.Time = Time;
		_o.CasterList = new List<IBatchBulletCasterT>();
		for (int i = 0; i < CasterListLength; i++)
		{
			_o.CasterList.Add(CasterList(i).HasValue ? CasterList(i).Value.UnPack() : null);
		}
	}

	public static Offset<IBatchBulletItem> Pack(FlatBufferBuilder builder, IBatchBulletItemT _o)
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
		VectorOffset casterListOffset = default;
		if (_o.CasterList != null)
		{
			Offset<IBatchBulletCaster>[] array = new Offset<IBatchBulletCaster>[_o.CasterList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IBatchBulletCaster.Pack(builder, _o.CasterList[i]);
			}
			casterListOffset = CreateCasterListVector(builder, array);
		}
		return CreateIBatchBulletItem(builder, _o.Time, casterListOffset);
	}
}
