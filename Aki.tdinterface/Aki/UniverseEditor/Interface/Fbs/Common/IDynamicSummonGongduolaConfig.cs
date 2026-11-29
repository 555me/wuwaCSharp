using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDynamicSummonGongduolaConfig : IFlatbufferObject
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

	public int Radius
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

	public int SummonPointsLength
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

	public static IDynamicSummonGongduolaConfig GetRootAsIDynamicSummonGongduolaConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSummonGongduolaConfig(_bb, default);
	}

	public static IDynamicSummonGongduolaConfig GetRootAsIDynamicSummonGongduolaConfig(ByteBuffer _bb, IDynamicSummonGongduolaConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSummonGongduolaConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicSummonGongduolaPoint? SummonPoints(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicSummonGongduolaPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicSummonGongduolaConfig> CreateIDynamicSummonGongduolaConfig(FlatBufferBuilder builder, int LevelId = 0, int Radius = 0, VectorOffset SummonPointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSummonPoints(builder, SummonPointsOffset);
		AddRadius(builder, Radius);
		AddLevelId(builder, LevelId);
		return EndIDynamicSummonGongduolaConfig(builder);
	}

	public static void StartIDynamicSummonGongduolaConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static void AddSummonPoints(FlatBufferBuilder builder, VectorOffset summonPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, summonPointsOffset.Value, 0);
	}

	public static VectorOffset CreateSummonPointsVector(FlatBufferBuilder builder, Offset<IDynamicSummonGongduolaPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSummonPointsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicSummonGongduolaPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicSummonGongduolaPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSummonPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicSummonGongduolaPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicSummonGongduolaPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSummonPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicSummonGongduolaPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSummonPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDynamicSummonGongduolaConfig> EndIDynamicSummonGongduolaConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSummonGongduolaConfig>(builder.EndTable());
	}

	public IDynamicSummonGongduolaConfigT UnPack()
	{
		IDynamicSummonGongduolaConfigT dynamicSummonGongduolaConfigT = new IDynamicSummonGongduolaConfigT();
		UnPackTo(dynamicSummonGongduolaConfigT);
		return dynamicSummonGongduolaConfigT;
	}

	public void UnPackTo(IDynamicSummonGongduolaConfigT _o)
	{
		_o.LevelId = LevelId;
		_o.Radius = Radius;
		_o.SummonPoints = new List<IDynamicSummonGongduolaPointT>();
		for (int i = 0; i < SummonPointsLength; i++)
		{
			_o.SummonPoints.Add(SummonPoints(i).HasValue ? SummonPoints(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDynamicSummonGongduolaConfig> Pack(FlatBufferBuilder builder, IDynamicSummonGongduolaConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset summonPointsOffset = default;
		if (_o.SummonPoints != null)
		{
			Offset<IDynamicSummonGongduolaPoint>[] array = new Offset<IDynamicSummonGongduolaPoint>[_o.SummonPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicSummonGongduolaPoint.Pack(builder, _o.SummonPoints[i]);
			}
			summonPointsOffset = CreateSummonPointsVector(builder, array);
		}
		return CreateIDynamicSummonGongduolaConfig(builder, _o.LevelId, _o.Radius, summonPointsOffset);
	}
}
