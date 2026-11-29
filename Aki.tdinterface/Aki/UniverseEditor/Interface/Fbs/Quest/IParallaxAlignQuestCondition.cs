using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IParallaxAlignQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? SourcePos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? TargetPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ErrorRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ExtraPairsLength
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

	public bool DetectMisaligned
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BallEntity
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

	public float BrightnessAdjustRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DefaultBrightness
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IColor? FinalColor
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IColor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float FixationTime
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static IParallaxAlignQuestCondition GetRootAsIParallaxAlignQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIParallaxAlignQuestCondition(_bb, default);
	}

	public static IParallaxAlignQuestCondition GetRootAsIParallaxAlignQuestCondition(ByteBuffer _bb, IParallaxAlignQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParallaxAlignQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IParallaxPointPair? ExtraPairs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IParallaxPointPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IParallaxAlignQuestCondition> CreateIParallaxAlignQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<IVectorInfo> SourcePosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> TargetPosOffset = default(Offset<IVectorInfo>), float ErrorRange = 0f, VectorOffset ExtraPairsOffset = default(VectorOffset), bool DetectMisaligned = false, int BallEntity = 0, float BrightnessAdjustRange = 0f, float DefaultBrightness = 0f, Offset<IColor> FinalColorOffset = default(Offset<IColor>), float FixationTime = 0f, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddFixationTime(builder, FixationTime);
		AddFinalColor(builder, FinalColorOffset);
		AddDefaultBrightness(builder, DefaultBrightness);
		AddBrightnessAdjustRange(builder, BrightnessAdjustRange);
		AddBallEntity(builder, BallEntity);
		AddExtraPairs(builder, ExtraPairsOffset);
		AddErrorRange(builder, ErrorRange);
		AddTargetPos(builder, TargetPosOffset);
		AddSourcePos(builder, SourcePosOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddDetectMisaligned(builder, DetectMisaligned);
		AddType(builder, Type);
		return EndIParallaxAlignQuestCondition(builder);
	}

	public static void StartIParallaxAlignQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddSourcePos(FlatBufferBuilder builder, Offset<IVectorInfo> sourcePosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, sourcePosOffset.Value, 0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IVectorInfo> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, targetPosOffset.Value, 0);
	}

	public static void AddErrorRange(FlatBufferBuilder builder, float errorRange)
	{
		builder.AddFloat(4, errorRange, 0.0);
	}

	public static void AddExtraPairs(FlatBufferBuilder builder, VectorOffset extraPairsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, extraPairsOffset.Value, 0);
	}

	public static VectorOffset CreateExtraPairsVector(FlatBufferBuilder builder, Offset<IParallaxPointPair>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraPairsVectorBlock(FlatBufferBuilder builder, Offset<IParallaxPointPair>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IParallaxPointPair>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraPairsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IParallaxPointPair>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IParallaxPointPair>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraPairsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IParallaxPointPair>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExtraPairsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDetectMisaligned(FlatBufferBuilder builder, bool detectMisaligned)
	{
		builder.AddBool(6, detectMisaligned, false);
	}

	public static void AddBallEntity(FlatBufferBuilder builder, int ballEntity)
	{
		builder.AddInt(7, ballEntity, 0);
	}

	public static void AddBrightnessAdjustRange(FlatBufferBuilder builder, float brightnessAdjustRange)
	{
		builder.AddFloat(8, brightnessAdjustRange, 0.0);
	}

	public static void AddDefaultBrightness(FlatBufferBuilder builder, float defaultBrightness)
	{
		builder.AddFloat(9, defaultBrightness, 0.0);
	}

	public static void AddFinalColor(FlatBufferBuilder builder, Offset<IColor> finalColorOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, finalColorOffset.Value, 0);
	}

	public static void AddFixationTime(FlatBufferBuilder builder, float fixationTime)
	{
		builder.AddFloat(11, fixationTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IParallaxAlignQuestCondition> EndIParallaxAlignQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParallaxAlignQuestCondition>(builder.EndTable());
	}

	public IParallaxAlignQuestConditionT UnPack()
	{
		IParallaxAlignQuestConditionT parallaxAlignQuestConditionT = new IParallaxAlignQuestConditionT();
		UnPackTo(parallaxAlignQuestConditionT);
		return parallaxAlignQuestConditionT;
	}

	public void UnPackTo(IParallaxAlignQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.SourcePos = (SourcePos.HasValue ? SourcePos.Value.UnPack() : null);
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.ErrorRange = ErrorRange;
		_o.ExtraPairs = new List<IParallaxPointPairT>();
		for (int i = 0; i < ExtraPairsLength; i++)
		{
			_o.ExtraPairs.Add(ExtraPairs(i).HasValue ? ExtraPairs(i).Value.UnPack() : null);
		}
		_o.DetectMisaligned = DetectMisaligned;
		_o.BallEntity = BallEntity;
		_o.BrightnessAdjustRange = BrightnessAdjustRange;
		_o.DefaultBrightness = DefaultBrightness;
		_o.FinalColor = (FinalColor.HasValue ? FinalColor.Value.UnPack() : null);
		_o.FixationTime = FixationTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IParallaxAlignQuestCondition> Pack(FlatBufferBuilder builder, IParallaxAlignQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<IVectorInfo> sourcePosOffset = ((_o.SourcePos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SourcePos));
		Offset<IVectorInfo> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetPos));
		VectorOffset extraPairsOffset = default;
		if (_o.ExtraPairs != null)
		{
			Offset<IParallaxPointPair>[] array = new Offset<IParallaxPointPair>[_o.ExtraPairs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IParallaxPointPair.Pack(builder, _o.ExtraPairs[i]);
			}
			extraPairsOffset = CreateExtraPairsVector(builder, array);
		}
		Offset<IColor> finalColorOffset = ((_o.FinalColor == null) ? default(Offset<IColor>) : IColor.Pack(builder, _o.FinalColor));
		return CreateIParallaxAlignQuestCondition(builder, _o.Type, preConditionsOffset, sourcePosOffset, targetPosOffset, _o.ErrorRange, extraPairsOffset, _o.DetectMisaligned, _o.BallEntity, _o.BrightnessAdjustRange, _o.DefaultBrightness, finalColorOffset, _o.FixationTime, _o.NullMask);
	}
}
