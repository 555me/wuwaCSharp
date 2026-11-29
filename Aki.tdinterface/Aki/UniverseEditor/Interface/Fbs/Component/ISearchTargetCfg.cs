using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISearchTargetCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AngleWeightLength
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

	public int LockConditionsLength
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

	public bool IgnoreDistanceWeight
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

	public static ISearchTargetCfg GetRootAsISearchTargetCfg(ByteBuffer _bb)
	{
		return GetRootAsISearchTargetCfg(_bb, default);
	}

	public static ISearchTargetCfg GetRootAsISearchTargetCfg(ByteBuffer _bb, ISearchTargetCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISearchTargetCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityAngleWeight? AngleWeight(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityAngleWeight).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IEntityCategoryWeight? LockConditions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityCategoryWeight).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISearchTargetCfg> CreateISearchTargetCfg(FlatBufferBuilder builder, VectorOffset AngleWeightOffset = default(VectorOffset), VectorOffset LockConditionsOffset = default(VectorOffset), bool IgnoreDistanceWeight = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLockConditions(builder, LockConditionsOffset);
		AddAngleWeight(builder, AngleWeightOffset);
		AddNullMask(builder, NullMask);
		AddIgnoreDistanceWeight(builder, IgnoreDistanceWeight);
		return EndISearchTargetCfg(builder);
	}

	public static void StartISearchTargetCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddAngleWeight(FlatBufferBuilder builder, VectorOffset angleWeightOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, angleWeightOffset.Value, 0);
	}

	public static VectorOffset CreateAngleWeightVector(FlatBufferBuilder builder, Offset<IEntityAngleWeight>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, Offset<IEntityAngleWeight>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityAngleWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityAngleWeight>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityAngleWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAngleWeightVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityAngleWeight>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAngleWeightVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLockConditions(FlatBufferBuilder builder, VectorOffset lockConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, lockConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateLockConditionsVector(FlatBufferBuilder builder, Offset<IEntityCategoryWeight>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLockConditionsVectorBlock(FlatBufferBuilder builder, Offset<IEntityCategoryWeight>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityCategoryWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLockConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityCategoryWeight>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityCategoryWeight>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLockConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityCategoryWeight>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLockConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIgnoreDistanceWeight(FlatBufferBuilder builder, bool ignoreDistanceWeight)
	{
		builder.AddBool(2, ignoreDistanceWeight, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISearchTargetCfg> EndISearchTargetCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISearchTargetCfg>(builder.EndTable());
	}

	public ISearchTargetCfgT UnPack()
	{
		ISearchTargetCfgT searchTargetCfgT = new ISearchTargetCfgT();
		UnPackTo(searchTargetCfgT);
		return searchTargetCfgT;
	}

	public void UnPackTo(ISearchTargetCfgT _o)
	{
		_o.AngleWeight = new List<IEntityAngleWeightT>();
		for (int i = 0; i < AngleWeightLength; i++)
		{
			_o.AngleWeight.Add(AngleWeight(i).HasValue ? AngleWeight(i).Value.UnPack() : null);
		}
		_o.LockConditions = new List<IEntityCategoryWeightT>();
		for (int j = 0; j < LockConditionsLength; j++)
		{
			_o.LockConditions.Add(LockConditions(j).HasValue ? LockConditions(j).Value.UnPack() : null);
		}
		_o.IgnoreDistanceWeight = IgnoreDistanceWeight;
		_o.NullMask = NullMask;
	}

	public static Offset<ISearchTargetCfg> Pack(FlatBufferBuilder builder, ISearchTargetCfgT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset angleWeightOffset = default;
		if (_o.AngleWeight != null)
		{
			Offset<IEntityAngleWeight>[] array = new Offset<IEntityAngleWeight>[_o.AngleWeight.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityAngleWeight.Pack(builder, _o.AngleWeight[i]);
			}
			angleWeightOffset = CreateAngleWeightVector(builder, array);
		}
		VectorOffset lockConditionsOffset = default;
		if (_o.LockConditions != null)
		{
			Offset<IEntityCategoryWeight>[] array2 = new Offset<IEntityCategoryWeight>[_o.LockConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IEntityCategoryWeight.Pack(builder, _o.LockConditions[j]);
			}
			lockConditionsOffset = CreateLockConditionsVector(builder, array2);
		}
		return CreateISearchTargetCfg(builder, angleWeightOffset, lockConditionsOffset, _o.IgnoreDistanceWeight, _o.NullMask);
	}
}
