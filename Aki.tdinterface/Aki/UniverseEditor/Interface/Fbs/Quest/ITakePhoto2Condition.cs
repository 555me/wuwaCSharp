using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2Condition : IFlatbufferObject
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

	public string TidConditionDescription
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TargetPreviewImagePath
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ITakePhoto2TimeCondition? TimeCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TimeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2PosCondition? PosCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2PosCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2CameraFovCondition? FovCondition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2CameraFovCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2SequenceCondition? SequenceCondition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2SequenceCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string BoundCameraSeqPath
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BackgroundImagePath
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PhotoTargetsTypeLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PhotoTargetsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITakePhoto2BeforeYourEyesMode? PhotoMode
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2BeforeYourEyesMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanDetectWhenNotTracking
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITakePhoto2CustomFovRange? CustomFovRange
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2CustomFovRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(34);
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

	public static ITakePhoto2Condition GetRootAsITakePhoto2Condition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2Condition(_bb, default);
	}

	public static ITakePhoto2Condition GetRootAsITakePhoto2Condition(ByteBuffer _bb, ITakePhoto2Condition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2Condition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidConditionDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidConditionDescriptionArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTargetPreviewImagePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTargetPreviewImagePathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetBoundCameraSeqPathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetBoundCameraSeqPathArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public Span<byte> GetBackgroundImagePathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetBackgroundImagePathArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public TTakePhoto2TargetConfig PhotoTargetsType(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return TTakePhoto2TargetConfig.NONE;
		}
		return (TTakePhoto2TargetConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTakePhoto2TargetConfig> GetPhotoTargetsTypeBytes()
	{
		return __p.__vector_as_span<TTakePhoto2TargetConfig>(24, 1);
	}

	public TTakePhoto2TargetConfig[] GetPhotoTargetsTypeArray()
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTakePhoto2TargetConfig[] array = new TTakePhoto2TargetConfig[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTakePhoto2TargetConfig)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? PhotoTargets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITakePhoto2Condition> CreateITakePhoto2Condition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), StringOffset TidConditionDescriptionOffset = default(StringOffset), StringOffset TargetPreviewImagePathOffset = default(StringOffset), Offset<ITakePhoto2TimeCondition> TimeConditionOffset = default(Offset<ITakePhoto2TimeCondition>), Offset<ITakePhoto2PosCondition> PosConditionOffset = default(Offset<ITakePhoto2PosCondition>), Offset<ITakePhoto2CameraFovCondition> FovConditionOffset = default(Offset<ITakePhoto2CameraFovCondition>), Offset<ITakePhoto2SequenceCondition> SequenceConditionOffset = default(Offset<ITakePhoto2SequenceCondition>), StringOffset BoundCameraSeqPathOffset = default(StringOffset), StringOffset BackgroundImagePathOffset = default(StringOffset), VectorOffset PhotoTargets_typeOffset = default(VectorOffset), VectorOffset PhotoTargetsOffset = default(VectorOffset), Offset<ITakePhoto2BeforeYourEyesMode> PhotoModeOffset = default(Offset<ITakePhoto2BeforeYourEyesMode>), bool CanDetectWhenNotTracking = false, Offset<ITakePhoto2CustomFovRange> CustomFovRangeOffset = default(Offset<ITakePhoto2CustomFovRange>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(16);
		AddCustomFovRange(builder, CustomFovRangeOffset);
		AddPhotoMode(builder, PhotoModeOffset);
		AddPhotoTargets(builder, PhotoTargetsOffset);
		AddPhotoTargetsType(builder, PhotoTargets_typeOffset);
		AddBackgroundImagePath(builder, BackgroundImagePathOffset);
		AddBoundCameraSeqPath(builder, BoundCameraSeqPathOffset);
		AddSequenceCondition(builder, SequenceConditionOffset);
		AddFovCondition(builder, FovConditionOffset);
		AddPosCondition(builder, PosConditionOffset);
		AddTimeCondition(builder, TimeConditionOffset);
		AddTargetPreviewImagePath(builder, TargetPreviewImagePathOffset);
		AddTidConditionDescription(builder, TidConditionDescriptionOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddCanDetectWhenNotTracking(builder, CanDetectWhenNotTracking);
		AddType(builder, Type);
		return EndITakePhoto2Condition(builder);
	}

	public static void StartITakePhoto2Condition(FlatBufferBuilder builder)
	{
		builder.StartTable(16);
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

	public static void AddTidConditionDescription(FlatBufferBuilder builder, StringOffset tidConditionDescriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidConditionDescriptionOffset.Value, 0);
	}

	public static void AddTargetPreviewImagePath(FlatBufferBuilder builder, StringOffset targetPreviewImagePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, targetPreviewImagePathOffset.Value, 0);
	}

	public static void AddTimeCondition(FlatBufferBuilder builder, Offset<ITakePhoto2TimeCondition> timeConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, timeConditionOffset.Value, 0);
	}

	public static void AddPosCondition(FlatBufferBuilder builder, Offset<ITakePhoto2PosCondition> posConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, posConditionOffset.Value, 0);
	}

	public static void AddFovCondition(FlatBufferBuilder builder, Offset<ITakePhoto2CameraFovCondition> fovConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, fovConditionOffset.Value, 0);
	}

	public static void AddSequenceCondition(FlatBufferBuilder builder, Offset<ITakePhoto2SequenceCondition> sequenceConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, sequenceConditionOffset.Value, 0);
	}

	public static void AddBoundCameraSeqPath(FlatBufferBuilder builder, StringOffset boundCameraSeqPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, boundCameraSeqPathOffset.Value, 0);
	}

	public static void AddBackgroundImagePath(FlatBufferBuilder builder, StringOffset backgroundImagePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, backgroundImagePathOffset.Value, 0);
	}

	public static void AddPhotoTargetsType(FlatBufferBuilder builder, VectorOffset photoTargetsTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, photoTargetsTypeOffset.Value, 0);
	}

	public static VectorOffset CreatePhotoTargetsTypeVector(FlatBufferBuilder builder, TTakePhoto2TargetConfig[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsTypeVectorBlock(FlatBufferBuilder builder, TTakePhoto2TargetConfig[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTakePhoto2TargetConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTakePhoto2TargetConfig> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTakePhoto2TargetConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTakePhoto2TargetConfig>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPhotoTargetsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddPhotoTargets(FlatBufferBuilder builder, VectorOffset photoTargetsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, photoTargetsOffset.Value, 0);
	}

	public static VectorOffset CreatePhotoTargetsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPhotoTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPhotoMode(FlatBufferBuilder builder, Offset<ITakePhoto2BeforeYourEyesMode> photoModeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, photoModeOffset.Value, 0);
	}

	public static void AddCanDetectWhenNotTracking(FlatBufferBuilder builder, bool canDetectWhenNotTracking)
	{
		builder.AddBool(13, canDetectWhenNotTracking, false);
	}

	public static void AddCustomFovRange(FlatBufferBuilder builder, Offset<ITakePhoto2CustomFovRange> customFovRangeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, customFovRangeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(15, nullMask, (byte)0);
	}

	public static Offset<ITakePhoto2Condition> EndITakePhoto2Condition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2Condition>(builder.EndTable());
	}

	public ITakePhoto2ConditionT UnPack()
	{
		ITakePhoto2ConditionT takePhoto2ConditionT = new ITakePhoto2ConditionT();
		UnPackTo(takePhoto2ConditionT);
		return takePhoto2ConditionT;
	}

	public void UnPackTo(ITakePhoto2ConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.TidConditionDescription = TidConditionDescription;
		_o.TargetPreviewImagePath = TargetPreviewImagePath;
		_o.TimeCondition = (TimeCondition.HasValue ? TimeCondition.Value.UnPack() : null);
		_o.PosCondition = (PosCondition.HasValue ? PosCondition.Value.UnPack() : null);
		_o.FovCondition = (FovCondition.HasValue ? FovCondition.Value.UnPack() : null);
		_o.SequenceCondition = (SequenceCondition.HasValue ? SequenceCondition.Value.UnPack() : null);
		_o.BoundCameraSeqPath = BoundCameraSeqPath;
		_o.BackgroundImagePath = BackgroundImagePath;
		_o.PhotoTargets = new List<TTakePhoto2TargetConfigUnion>();
		for (int i = 0; i < PhotoTargetsLength; i++)
		{
			TTakePhoto2TargetConfigUnion tTakePhoto2TargetConfigUnion = new TTakePhoto2TargetConfigUnion();
			tTakePhoto2TargetConfigUnion.Type = PhotoTargetsType(i);
			switch (PhotoTargetsType(i))
			{
			case TTakePhoto2TargetConfig.ITakePhoto2EntityTarget:
				tTakePhoto2TargetConfigUnion.Value = (this.PhotoTargets<ITakePhoto2EntityTarget>(i).HasValue ? this.PhotoTargets<ITakePhoto2EntityTarget>(i).Value.UnPack() : null);
				break;
			case TTakePhoto2TargetConfig.ITakePhoto2PhotoTargetEntityTarget:
				tTakePhoto2TargetConfigUnion.Value = (this.PhotoTargets<ITakePhoto2PhotoTargetEntityTarget>(i).HasValue ? this.PhotoTargets<ITakePhoto2PhotoTargetEntityTarget>(i).Value.UnPack() : null);
				break;
			case TTakePhoto2TargetConfig.ITakePhoto2TaggedActorTarget:
				tTakePhoto2TargetConfigUnion.Value = (this.PhotoTargets<ITakePhoto2TaggedActorTarget>(i).HasValue ? this.PhotoTargets<ITakePhoto2TaggedActorTarget>(i).Value.UnPack() : null);
				break;
			case TTakePhoto2TargetConfig.ITakePhoto2TargetEntityType:
				tTakePhoto2TargetConfigUnion.Value = (this.PhotoTargets<ITakePhoto2TargetEntityType>(i).HasValue ? this.PhotoTargets<ITakePhoto2TargetEntityType>(i).Value.UnPack() : null);
				break;
			}
			_o.PhotoTargets.Add(tTakePhoto2TargetConfigUnion);
		}
		_o.PhotoMode = (PhotoMode.HasValue ? PhotoMode.Value.UnPack() : null);
		_o.CanDetectWhenNotTracking = CanDetectWhenNotTracking;
		_o.CustomFovRange = (CustomFovRange.HasValue ? CustomFovRange.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITakePhoto2Condition> Pack(FlatBufferBuilder builder, ITakePhoto2ConditionT _o)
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
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		StringOffset tidConditionDescriptionOffset = ((_o.TidConditionDescription == null) ? default(StringOffset) : builder.CreateString(_o.TidConditionDescription));
		StringOffset targetPreviewImagePathOffset = ((_o.TargetPreviewImagePath == null) ? default(StringOffset) : builder.CreateString(_o.TargetPreviewImagePath));
		Offset<ITakePhoto2TimeCondition> timeConditionOffset = ((_o.TimeCondition == null) ? default(Offset<ITakePhoto2TimeCondition>) : ITakePhoto2TimeCondition.Pack(builder, _o.TimeCondition));
		Offset<ITakePhoto2PosCondition> posConditionOffset = ((_o.PosCondition == null) ? default(Offset<ITakePhoto2PosCondition>) : ITakePhoto2PosCondition.Pack(builder, _o.PosCondition));
		Offset<ITakePhoto2CameraFovCondition> fovConditionOffset = ((_o.FovCondition == null) ? default(Offset<ITakePhoto2CameraFovCondition>) : ITakePhoto2CameraFovCondition.Pack(builder, _o.FovCondition));
		Offset<ITakePhoto2SequenceCondition> sequenceConditionOffset = ((_o.SequenceCondition == null) ? default(Offset<ITakePhoto2SequenceCondition>) : ITakePhoto2SequenceCondition.Pack(builder, _o.SequenceCondition));
		StringOffset boundCameraSeqPathOffset = ((_o.BoundCameraSeqPath == null) ? default(StringOffset) : builder.CreateString(_o.BoundCameraSeqPath));
		StringOffset backgroundImagePathOffset = ((_o.BackgroundImagePath == null) ? default(StringOffset) : builder.CreateString(_o.BackgroundImagePath));
		VectorOffset photoTargets_typeOffset = default;
		if (_o.PhotoTargets != null)
		{
			TTakePhoto2TargetConfig[] array = new TTakePhoto2TargetConfig[_o.PhotoTargets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.PhotoTargets[i].Type;
			}
			photoTargets_typeOffset = CreatePhotoTargetsTypeVector(builder, array);
		}
		VectorOffset photoTargetsOffset = default;
		if (_o.PhotoTargets != null)
		{
			int[] array2 = new int[_o.PhotoTargets.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTakePhoto2TargetConfigUnion.Pack(builder, _o.PhotoTargets[j]);
			}
			photoTargetsOffset = CreatePhotoTargetsVector(builder, array2);
		}
		Offset<ITakePhoto2BeforeYourEyesMode> photoModeOffset = ((_o.PhotoMode == null) ? default(Offset<ITakePhoto2BeforeYourEyesMode>) : ITakePhoto2BeforeYourEyesMode.Pack(builder, _o.PhotoMode));
		Offset<ITakePhoto2CustomFovRange> customFovRangeOffset = ((_o.CustomFovRange == null) ? default(Offset<ITakePhoto2CustomFovRange>) : ITakePhoto2CustomFovRange.Pack(builder, _o.CustomFovRange));
		return CreateITakePhoto2Condition(builder, _o.Type, preConditionsOffset, tidConditionDescriptionOffset, targetPreviewImagePathOffset, timeConditionOffset, posConditionOffset, fovConditionOffset, sequenceConditionOffset, boundCameraSeqPathOffset, backgroundImagePathOffset, photoTargets_typeOffset, photoTargetsOffset, photoModeOffset, _o.CanDetectWhenNotTracking, customFovRangeOffset, _o.NullMask);
	}
}
