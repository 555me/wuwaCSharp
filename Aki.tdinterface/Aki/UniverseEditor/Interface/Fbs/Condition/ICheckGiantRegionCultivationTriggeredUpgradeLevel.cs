using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckGiantRegionCultivationTriggeredUpgradeLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantEcoType EcoType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantEcoType.Fire;
			}
			return (EGiantEcoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelsLength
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

	public static ICheckGiantRegionCultivationTriggeredUpgradeLevel GetRootAsICheckGiantRegionCultivationTriggeredUpgradeLevel(ByteBuffer _bb)
	{
		return GetRootAsICheckGiantRegionCultivationTriggeredUpgradeLevel(_bb, default);
	}

	public static ICheckGiantRegionCultivationTriggeredUpgradeLevel GetRootAsICheckGiantRegionCultivationTriggeredUpgradeLevel(ByteBuffer _bb, ICheckGiantRegionCultivationTriggeredUpgradeLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckGiantRegionCultivationTriggeredUpgradeLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Levels(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetLevelsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<ICheckGiantRegionCultivationTriggeredUpgradeLevel> CreateICheckGiantRegionCultivationTriggeredUpgradeLevel(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EGiantEcoType EcoType = EGiantEcoType.Fire, VectorOffset LevelsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevels(builder, LevelsOffset);
		AddEcoType(builder, EcoType);
		AddType(builder, Type);
		return EndICheckGiantRegionCultivationTriggeredUpgradeLevel(builder);
	}

	public static void StartICheckGiantRegionCultivationTriggeredUpgradeLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEcoType(FlatBufferBuilder builder, EGiantEcoType ecoType)
	{
		builder.AddByte(1, (byte)ecoType, (byte)0);
	}

	public static void AddLevels(FlatBufferBuilder builder, VectorOffset levelsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckGiantRegionCultivationTriggeredUpgradeLevel> EndICheckGiantRegionCultivationTriggeredUpgradeLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckGiantRegionCultivationTriggeredUpgradeLevel>(builder.EndTable());
	}

	public ICheckGiantRegionCultivationTriggeredUpgradeLevelT UnPack()
	{
		ICheckGiantRegionCultivationTriggeredUpgradeLevelT checkGiantRegionCultivationTriggeredUpgradeLevelT = new ICheckGiantRegionCultivationTriggeredUpgradeLevelT();
		UnPackTo(checkGiantRegionCultivationTriggeredUpgradeLevelT);
		return checkGiantRegionCultivationTriggeredUpgradeLevelT;
	}

	public void UnPackTo(ICheckGiantRegionCultivationTriggeredUpgradeLevelT _o)
	{
		_o.Type = Type;
		_o.EcoType = EcoType;
		_o.Levels = new List<int>();
		for (int i = 0; i < LevelsLength; i++)
		{
			_o.Levels.Add(Levels(i));
		}
	}

	public static Offset<ICheckGiantRegionCultivationTriggeredUpgradeLevel> Pack(FlatBufferBuilder builder, ICheckGiantRegionCultivationTriggeredUpgradeLevelT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset levelsOffset = default;
		if (_o.Levels != null)
		{
			int[] data = _o.Levels.ToArray();
			levelsOffset = CreateLevelsVector(builder, data);
		}
		return CreateICheckGiantRegionCultivationTriggeredUpgradeLevel(builder, _o.Type, _o.EcoType, levelsOffset);
	}
}
