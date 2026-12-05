using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct IMainWpPartitionData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SubWpDataLength
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IMainWpPartitionData GetRootAsIMainWpPartitionData(ByteBuffer _bb)
	{
		return GetRootAsIMainWpPartitionData(_bb, default);
	}

	public static IMainWpPartitionData GetRootAsIMainWpPartitionData(ByteBuffer _bb, IMainWpPartitionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMainWpPartitionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISubWpData? SubWpData(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ISubWpData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMainWpPartitionData> CreateIMainWpPartitionData(FlatBufferBuilder builder, VectorOffset SubWpDataOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSubWpData(builder, SubWpDataOffset);
		return EndIMainWpPartitionData(builder);
	}

	public static void StartIMainWpPartitionData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSubWpData(FlatBufferBuilder builder, VectorOffset subWpDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, subWpDataOffset.Value, 0);
	}

	public static VectorOffset CreateSubWpDataVector(FlatBufferBuilder builder, Offset<ISubWpData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubWpDataVectorBlock(FlatBufferBuilder builder, Offset<ISubWpData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISubWpData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubWpDataVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISubWpData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISubWpData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubWpDataVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISubWpData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubWpDataVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMainWpPartitionData> EndIMainWpPartitionData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMainWpPartitionData>(builder.EndTable());
	}

	public IMainWpPartitionDataT UnPack()
	{
		IMainWpPartitionDataT mainWpPartitionDataT = new IMainWpPartitionDataT();
		UnPackTo(mainWpPartitionDataT);
		return mainWpPartitionDataT;
	}

	public void UnPackTo(IMainWpPartitionDataT _o)
	{
		_o.SubWpData = new List<ISubWpDataT>();
		for (int i = 0; i < SubWpDataLength; i++)
		{
			_o.SubWpData.Add(SubWpData(i).HasValue ? SubWpData(i).Value.UnPack() : null);
		}
	}

	public static Offset<IMainWpPartitionData> Pack(FlatBufferBuilder builder, IMainWpPartitionDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset subWpDataOffset = default;
		if (_o.SubWpData != null)
		{
			Offset<ISubWpData>[] array = new Offset<ISubWpData>[_o.SubWpData.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISubWpData.Pack(builder, _o.SubWpData[i]);
			}
			subWpDataOffset = CreateSubWpDataVector(builder, array);
		}
		return CreateIMainWpPartitionData(builder, subWpDataOffset);
	}
}
