using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockLevelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Difficulty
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

	public IRollBlockBoardConfig? GridConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRollBlockBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DefaultControlledBlockId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HintStepThreshold
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HintStepsTypeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HintStepsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RewardId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubCameraTag
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IRollBlockLevelConfig GetRootAsIRollBlockLevelConfig(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockLevelConfig(_bb, default);
	}

	public static IRollBlockLevelConfig GetRootAsIRollBlockLevelConfig(ByteBuffer _bb, IRollBlockLevelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockLevelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TRollBlockHintStep HintStepsType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TRollBlockHintStep.NONE;
		}
		return (TRollBlockHintStep)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TRollBlockHintStep> GetHintStepsTypeBytes()
	{
		return __p.__vector_as_span<TRollBlockHintStep>(12, 1);
	}

	public TRollBlockHintStep[] GetHintStepsTypeArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TRollBlockHintStep[] array = new TRollBlockHintStep[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TRollBlockHintStep)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? HintSteps<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IRollBlockLevelConfig> CreateIRollBlockLevelConfig(FlatBufferBuilder builder, int Difficulty = 0, Offset<IRollBlockBoardConfig> GridConfigOffset = default(Offset<IRollBlockBoardConfig>), int DefaultControlledBlockId = 0, int HintStepThreshold = 0, VectorOffset HintSteps_typeOffset = default(VectorOffset), VectorOffset HintStepsOffset = default(VectorOffset), int RewardId = 0, int SubCameraTag = 0, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddSubCameraTag(builder, SubCameraTag);
		AddRewardId(builder, RewardId);
		AddHintSteps(builder, HintStepsOffset);
		AddHintStepsType(builder, HintSteps_typeOffset);
		AddHintStepThreshold(builder, HintStepThreshold);
		AddDefaultControlledBlockId(builder, DefaultControlledBlockId);
		AddGridConfig(builder, GridConfigOffset);
		AddDifficulty(builder, Difficulty);
		AddNullMask(builder, NullMask);
		return EndIRollBlockLevelConfig(builder);
	}

	public static void StartIRollBlockLevelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDifficulty(FlatBufferBuilder builder, int difficulty)
	{
		builder.AddInt(0, difficulty, 0);
	}

	public static void AddGridConfig(FlatBufferBuilder builder, Offset<IRollBlockBoardConfig> gridConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gridConfigOffset.Value, 0);
	}

	public static void AddDefaultControlledBlockId(FlatBufferBuilder builder, int defaultControlledBlockId)
	{
		builder.AddInt(2, defaultControlledBlockId, 0);
	}

	public static void AddHintStepThreshold(FlatBufferBuilder builder, int hintStepThreshold)
	{
		builder.AddInt(3, hintStepThreshold, 0);
	}

	public static void AddHintStepsType(FlatBufferBuilder builder, VectorOffset hintStepsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, hintStepsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateHintStepsTypeVector(FlatBufferBuilder builder, TRollBlockHintStep[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, TRollBlockHintStep[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TRollBlockHintStep>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TRollBlockHintStep> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TRollBlockHintStep>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TRollBlockHintStep>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHintStepsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddHintSteps(FlatBufferBuilder builder, VectorOffset hintStepsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, hintStepsOffset.Value, 0);
	}

	public static VectorOffset CreateHintStepsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHintStepsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(6, rewardId, 0);
	}

	public static void AddSubCameraTag(FlatBufferBuilder builder, int subCameraTag)
	{
		builder.AddInt(7, subCameraTag, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IRollBlockLevelConfig> EndIRollBlockLevelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockLevelConfig>(builder.EndTable());
	}

	public IRollBlockLevelConfigT UnPack()
	{
		IRollBlockLevelConfigT rollBlockLevelConfigT = new IRollBlockLevelConfigT();
		UnPackTo(rollBlockLevelConfigT);
		return rollBlockLevelConfigT;
	}

	public void UnPackTo(IRollBlockLevelConfigT _o)
	{
		_o.Difficulty = Difficulty;
		_o.GridConfig = (GridConfig.HasValue ? GridConfig.Value.UnPack() : null);
		_o.DefaultControlledBlockId = DefaultControlledBlockId;
		_o.HintStepThreshold = HintStepThreshold;
		_o.HintSteps = new List<TRollBlockHintStepUnion>();
		for (int i = 0; i < HintStepsLength; i++)
		{
			TRollBlockHintStepUnion tRollBlockHintStepUnion = new TRollBlockHintStepUnion();
			tRollBlockHintStepUnion.Type = HintStepsType(i);
			switch (HintStepsType(i))
			{
			case TRollBlockHintStep.IRollBlockHintStepJump:
				tRollBlockHintStepUnion.Value = (this.HintSteps<IRollBlockHintStepJump>(i).HasValue ? this.HintSteps<IRollBlockHintStepJump>(i).Value.UnPack() : null);
				break;
			case TRollBlockHintStep.IRollBlockHintStepOperation:
				tRollBlockHintStepUnion.Value = (this.HintSteps<IRollBlockHintStepOperation>(i).HasValue ? this.HintSteps<IRollBlockHintStepOperation>(i).Value.UnPack() : null);
				break;
			case TRollBlockHintStep.IRollBlockHintStepRoll:
				tRollBlockHintStepUnion.Value = (this.HintSteps<IRollBlockHintStepRoll>(i).HasValue ? this.HintSteps<IRollBlockHintStepRoll>(i).Value.UnPack() : null);
				break;
			}
			_o.HintSteps.Add(tRollBlockHintStepUnion);
		}
		_o.RewardId = RewardId;
		_o.SubCameraTag = SubCameraTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IRollBlockLevelConfig> Pack(FlatBufferBuilder builder, IRollBlockLevelConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRollBlockBoardConfig> gridConfigOffset = ((_o.GridConfig == null) ? default(Offset<IRollBlockBoardConfig>) : IRollBlockBoardConfig.Pack(builder, _o.GridConfig));
		VectorOffset hintSteps_typeOffset = default;
		if (_o.HintSteps != null)
		{
			TRollBlockHintStep[] array = new TRollBlockHintStep[_o.HintSteps.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.HintSteps[i].Type;
			}
			hintSteps_typeOffset = CreateHintStepsTypeVector(builder, array);
		}
		VectorOffset hintStepsOffset = default;
		if (_o.HintSteps != null)
		{
			int[] array2 = new int[_o.HintSteps.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TRollBlockHintStepUnion.Pack(builder, _o.HintSteps[j]);
			}
			hintStepsOffset = CreateHintStepsVector(builder, array2);
		}
		return CreateIRollBlockLevelConfig(builder, _o.Difficulty, gridConfigOffset, _o.DefaultControlledBlockId, _o.HintStepThreshold, hintSteps_typeOffset, hintStepsOffset, _o.RewardId, _o.SubCameraTag, _o.NullMask);
	}
}
