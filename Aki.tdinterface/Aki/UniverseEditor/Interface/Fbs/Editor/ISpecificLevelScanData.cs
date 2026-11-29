using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ISpecificLevelScanData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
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

	public int LevelIdsLength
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

	public static ISpecificLevelScanData GetRootAsISpecificLevelScanData(ByteBuffer _bb)
	{
		return GetRootAsISpecificLevelScanData(_bb, default);
	}

	public static ISpecificLevelScanData GetRootAsISpecificLevelScanData(ByteBuffer _bb, ISpecificLevelScanData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecificLevelScanData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetLevelIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ISpecificLevelScanData> CreateISpecificLevelScanData(FlatBufferBuilder builder, bool IsEnable = false, VectorOffset LevelIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLevelIds(builder, LevelIdsOffset);
		AddIsEnable(builder, IsEnable);
		return EndISpecificLevelScanData(builder);
	}

	public static void StartISpecificLevelScanData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(0, isEnable, false);
	}

	public static void AddLevelIds(FlatBufferBuilder builder, VectorOffset levelIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, levelIdsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISpecificLevelScanData> EndISpecificLevelScanData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecificLevelScanData>(builder.EndTable());
	}

	public ISpecificLevelScanDataT UnPack()
	{
		ISpecificLevelScanDataT specificLevelScanDataT = new ISpecificLevelScanDataT();
		UnPackTo(specificLevelScanDataT);
		return specificLevelScanDataT;
	}

	public void UnPackTo(ISpecificLevelScanDataT _o)
	{
		_o.IsEnable = IsEnable;
		_o.LevelIds = new List<int>();
		for (int i = 0; i < LevelIdsLength; i++)
		{
			_o.LevelIds.Add(LevelIds(i));
		}
	}

	public static Offset<ISpecificLevelScanData> Pack(FlatBufferBuilder builder, ISpecificLevelScanDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset levelIdsOffset = default;
		if (_o.LevelIds != null)
		{
			int[] data = _o.LevelIds.ToArray();
			levelIdsOffset = CreateLevelIdsVector(builder, data);
		}
		return CreateISpecificLevelScanData(builder, _o.IsEnable, levelIdsOffset);
	}
}
