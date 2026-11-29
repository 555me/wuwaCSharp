using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int QuestIdsLength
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

	public float Range
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ExitRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ForbiddenRange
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

	public IInteractScreenDetectShapeCircle? ScreenDetectLimit
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractScreenDetectShapeCircle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RangesByTagsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EDoInteract DoIntactType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EDoInteract.Direct;
			}
			return (EDoInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IInteractSectorRange? SectorRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractSectorRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInteractPlayerDiractionOption SectorRangeFromPlayerToEntityType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TInteractPlayerDiractionOption.NONE;
			}
			return (TInteractPlayerDiractionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OptionsLength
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

	public IRandomInteract? RandomInteract
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IRandomInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EInteractDefaultIcon InteractDefaultIcon
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return EInteractDefaultIcon.Collect;
			}
			return (EInteractDefaultIcon)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInteractIcon InteractIcon
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return EInteractIcon.Dialog;
			}
			return (EInteractIcon)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInteractTurnAround TurnAroundType
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return EInteractTurnAround.FaceEachOther;
			}
			return (EInteractTurnAround)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsWaitForTurnAroundComplete
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsWaitForInteractComplete
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPlayFlow? PreFlow
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidContent
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? InteractPointOffset
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IFishingPointAdditionalInfo? InteractAdditionalInfo
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IFishingPointAdditionalInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractPointIconConfig? PointIconConfig
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractPointIconConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractCameraOffsetConfig? InteractCameraOffsetConfig
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractCameraOffsetConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInteractStyle InteractStyleTypeType
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return TInteractStyle.NONE;
			}
			return (TInteractStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInterruptMontageType InterruptMontageType
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return EInterruptMontageType.InterruptAtEnd;
			}
			return (EInterruptMontageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NotInterruptPlotModeLevelD
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractComponent GetRootAsIInteractComponent(ByteBuffer _bb)
	{
		return GetRootAsIInteractComponent(_bb, default);
	}

	public static IInteractComponent GetRootAsIInteractComponent(ByteBuffer _bb, IInteractComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int QuestIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetQuestIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IRangeByTag? RangesByTags(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IRangeByTag).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? SectorRangeFromPlayerToEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractPlayerDiractionToLeisure SectorRangeFromPlayerToEntityAsIInteractPlayerDiractionToLeisure()
	{
		return this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToLeisure>().Value;
	}

	public IInteractPlayerDiractionToNpc SectorRangeFromPlayerToEntityAsIInteractPlayerDiractionToNpc()
	{
		return this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToNpc>().Value;
	}

	public IInteractOption? Options(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IInteractOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(42);
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(46, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? InteractStyleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractStyleDarkTideDropItem InteractStyleTypeAsIInteractStyleDarkTideDropItem()
	{
		return this.InteractStyleType<IInteractStyleDarkTideDropItem>().Value;
	}

	public IInteractStyleEntityPart InteractStyleTypeAsIInteractStyleEntityPart()
	{
		return this.InteractStyleType<IInteractStyleEntityPart>().Value;
	}

	public IInteractStylePanorama InteractStyleTypeAsIInteractStylePanorama()
	{
		return this.InteractStyleType<IInteractStylePanorama>().Value;
	}

	public static Offset<IInteractComponent> CreateIInteractComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset QuestIdsOffset = default(VectorOffset), float Range = 0f, float ExitRange = 0f, float ForbiddenRange = 0f, Offset<IInteractScreenDetectShapeCircle> ScreenDetectLimitOffset = default(Offset<IInteractScreenDetectShapeCircle>), VectorOffset RangesByTagsOffset = default(VectorOffset), EDoInteract DoIntactType = EDoInteract.Direct, Offset<IInteractSectorRange> SectorRangeOffset = default(Offset<IInteractSectorRange>), TInteractPlayerDiractionOption SectorRangeFromPlayerToEntity_type = TInteractPlayerDiractionOption.NONE, int SectorRangeFromPlayerToEntityOffset = 0, VectorOffset OptionsOffset = default(VectorOffset), Offset<IRandomInteract> RandomInteractOffset = default(Offset<IRandomInteract>), EInteractDefaultIcon InteractDefaultIcon = EInteractDefaultIcon.Collect, EInteractIcon InteractIcon = EInteractIcon.Dialog, EInteractTurnAround TurnAroundType = EInteractTurnAround.FaceEachOther, bool IsWaitForTurnAroundComplete = false, bool IsWaitForInteractComplete = false, Offset<IPlayFlow> PreFlowOffset = default(Offset<IPlayFlow>), StringOffset TidContentOffset = default(StringOffset), Offset<IVectorInfo> InteractPointOffsetOffset = default(Offset<IVectorInfo>), VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), Offset<IFishingPointAdditionalInfo> InteractAdditionalInfoOffset = default(Offset<IFishingPointAdditionalInfo>), Offset<IInteractPointIconConfig> PointIconConfigOffset = default(Offset<IInteractPointIconConfig>), Offset<IInteractCameraOffsetConfig> InteractCameraOffsetConfigOffset = default(Offset<IInteractCameraOffsetConfig>), TInteractStyle InteractStyleType_type = TInteractStyle.NONE, int InteractStyleTypeOffset = 0, EInterruptMontageType InterruptMontageType = EInterruptMontageType.InterruptAtEnd, bool NotInterruptPlotModeLevelD = false, ushort NullMask = 0)
	{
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(31);
		AddInteractStyleType(builder, InteractStyleTypeOffset);
		AddInteractCameraOffsetConfig(builder, InteractCameraOffsetConfigOffset);
		AddPointIconConfig(builder, PointIconConfigOffset);
		AddInteractAdditionalInfo(builder, InteractAdditionalInfoOffset);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddInteractPointOffset(builder, InteractPointOffsetOffset);
		AddTidContent(builder, TidContentOffset);
		AddPreFlow(builder, PreFlowOffset);
		AddRandomInteract(builder, RandomInteractOffset);
		AddOptions(builder, OptionsOffset);
		AddSectorRangeFromPlayerToEntity(builder, SectorRangeFromPlayerToEntityOffset);
		AddSectorRange(builder, SectorRangeOffset);
		AddRangesByTags(builder, RangesByTagsOffset);
		AddScreenDetectLimit(builder, ScreenDetectLimitOffset);
		AddForbiddenRange(builder, ForbiddenRange);
		AddExitRange(builder, ExitRange);
		AddRange(builder, Range);
		AddQuestIds(builder, QuestIdsOffset);
		AddNullMask(builder, NullMask);
		AddNotInterruptPlotModeLevelD(builder, NotInterruptPlotModeLevelD);
		AddInterruptMontageType(builder, InterruptMontageType);
		AddInteractStyleTypeType(builder, InteractStyleType_type);
		AddIsWaitForInteractComplete(builder, IsWaitForInteractComplete);
		AddIsWaitForTurnAroundComplete(builder, IsWaitForTurnAroundComplete);
		AddTurnAroundType(builder, TurnAroundType);
		AddInteractIcon(builder, InteractIcon);
		AddInteractDefaultIcon(builder, InteractDefaultIcon);
		AddSectorRangeFromPlayerToEntityType(builder, SectorRangeFromPlayerToEntity_type);
		AddDoIntactType(builder, DoIntactType);
		AddDisabled(builder, Disabled);
		return EndIInteractComponent(builder);
	}

	public static void StartIInteractComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(31);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddQuestIds(FlatBufferBuilder builder, VectorOffset questIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, questIdsOffset.Value, 0);
	}

	public static VectorOffset CreateQuestIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateQuestIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartQuestIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(2, range, 0.0);
	}

	public static void AddExitRange(FlatBufferBuilder builder, float exitRange)
	{
		builder.AddFloat(3, exitRange, 0.0);
	}

	public static void AddForbiddenRange(FlatBufferBuilder builder, float forbiddenRange)
	{
		builder.AddFloat(4, forbiddenRange, 0.0);
	}

	public static void AddScreenDetectLimit(FlatBufferBuilder builder, Offset<IInteractScreenDetectShapeCircle> screenDetectLimitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, screenDetectLimitOffset.Value, 0);
	}

	public static void AddRangesByTags(FlatBufferBuilder builder, VectorOffset rangesByTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, rangesByTagsOffset.Value, 0);
	}

	public static VectorOffset CreateRangesByTagsVector(FlatBufferBuilder builder, Offset<IRangeByTag>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesByTagsVectorBlock(FlatBufferBuilder builder, Offset<IRangeByTag>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRangeByTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesByTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRangeByTag>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRangeByTag>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangesByTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRangeByTag>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangesByTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDoIntactType(FlatBufferBuilder builder, EDoInteract doIntactType)
	{
		builder.AddByte(7, (byte)doIntactType, (byte)0);
	}

	public static void AddSectorRange(FlatBufferBuilder builder, Offset<IInteractSectorRange> sectorRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, sectorRangeOffset.Value, 0);
	}

	public static void AddSectorRangeFromPlayerToEntityType(FlatBufferBuilder builder, TInteractPlayerDiractionOption sectorRangeFromPlayerToEntityType)
	{
		builder.AddByte(9, (byte)sectorRangeFromPlayerToEntityType, (byte)0);
	}

	public static void AddSectorRangeFromPlayerToEntity(FlatBufferBuilder builder, int sectorRangeFromPlayerToEntityOffset)
	{
		builder.AddOffset(10, sectorRangeFromPlayerToEntityOffset, 0);
	}

	public static void AddOptions(FlatBufferBuilder builder, VectorOffset optionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, optionsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionsVector(FlatBufferBuilder builder, Offset<IInteractOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, Offset<IInteractOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInteractOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInteractOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRandomInteract(FlatBufferBuilder builder, Offset<IRandomInteract> randomInteractOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, randomInteractOffset.Value, 0);
	}

	public static void AddInteractDefaultIcon(FlatBufferBuilder builder, EInteractDefaultIcon interactDefaultIcon)
	{
		builder.AddByte(13, (byte)interactDefaultIcon, (byte)0);
	}

	public static void AddInteractIcon(FlatBufferBuilder builder, EInteractIcon interactIcon)
	{
		builder.AddByte(14, (byte)interactIcon, (byte)0);
	}

	public static void AddTurnAroundType(FlatBufferBuilder builder, EInteractTurnAround turnAroundType)
	{
		builder.AddByte(15, (byte)turnAroundType, (byte)0);
	}

	public static void AddIsWaitForTurnAroundComplete(FlatBufferBuilder builder, bool isWaitForTurnAroundComplete)
	{
		builder.AddBool(16, isWaitForTurnAroundComplete, false);
	}

	public static void AddIsWaitForInteractComplete(FlatBufferBuilder builder, bool isWaitForInteractComplete)
	{
		builder.AddBool(17, isWaitForInteractComplete, false);
	}

	public static void AddPreFlow(FlatBufferBuilder builder, Offset<IPlayFlow> preFlowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(18, preFlowOffset.Value, 0);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, tidContentOffset.Value, 0);
	}

	public static void AddInteractPointOffset(FlatBufferBuilder builder, Offset<IVectorInfo> interactPointOffsetOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, interactPointOffsetOffset.Value, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInteractAdditionalInfo(FlatBufferBuilder builder, Offset<IFishingPointAdditionalInfo> interactAdditionalInfoOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, interactAdditionalInfoOffset.Value, 0);
	}

	public static void AddPointIconConfig(FlatBufferBuilder builder, Offset<IInteractPointIconConfig> pointIconConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(24, pointIconConfigOffset.Value, 0);
	}

	public static void AddInteractCameraOffsetConfig(FlatBufferBuilder builder, Offset<IInteractCameraOffsetConfig> interactCameraOffsetConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, interactCameraOffsetConfigOffset.Value, 0);
	}

	public static void AddInteractStyleTypeType(FlatBufferBuilder builder, TInteractStyle interactStyleTypeType)
	{
		builder.AddByte(26, (byte)interactStyleTypeType, (byte)0);
	}

	public static void AddInteractStyleType(FlatBufferBuilder builder, int interactStyleTypeOffset)
	{
		builder.AddOffset(27, interactStyleTypeOffset, 0);
	}

	public static void AddInterruptMontageType(FlatBufferBuilder builder, EInterruptMontageType interruptMontageType)
	{
		builder.AddByte(28, (byte)interruptMontageType, (byte)0);
	}

	public static void AddNotInterruptPlotModeLevelD(FlatBufferBuilder builder, bool notInterruptPlotModeLevelD)
	{
		builder.AddBool(29, notInterruptPlotModeLevelD, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(30, nullMask, (ushort)0);
	}

	public static Offset<IInteractComponent> EndIInteractComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractComponent>(builder.EndTable());
	}

	public IInteractComponentT UnPack()
	{
		IInteractComponentT interactComponentT = new IInteractComponentT();
		UnPackTo(interactComponentT);
		return interactComponentT;
	}

	public void UnPackTo(IInteractComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.QuestIds = new List<int>();
		for (int i = 0; i < QuestIdsLength; i++)
		{
			_o.QuestIds.Add(QuestIds(i));
		}
		_o.Range = Range;
		_o.ExitRange = ExitRange;
		_o.ForbiddenRange = ForbiddenRange;
		_o.ScreenDetectLimit = (ScreenDetectLimit.HasValue ? ScreenDetectLimit.Value.UnPack() : null);
		_o.RangesByTags = new List<IRangeByTagT>();
		for (int j = 0; j < RangesByTagsLength; j++)
		{
			_o.RangesByTags.Add(RangesByTags(j).HasValue ? RangesByTags(j).Value.UnPack() : null);
		}
		_o.DoIntactType = DoIntactType;
		_o.SectorRange = (SectorRange.HasValue ? SectorRange.Value.UnPack() : null);
		_o.SectorRangeFromPlayerToEntity = new TInteractPlayerDiractionOptionUnion();
		_o.SectorRangeFromPlayerToEntity.Type = SectorRangeFromPlayerToEntityType;
		switch (SectorRangeFromPlayerToEntityType)
		{
		case TInteractPlayerDiractionOption.IInteractPlayerDiractionToLeisure:
			_o.SectorRangeFromPlayerToEntity.Value = (this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToLeisure>().HasValue ? this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToLeisure>().Value.UnPack() : null);
			break;
		case TInteractPlayerDiractionOption.IInteractPlayerDiractionToNpc:
			_o.SectorRangeFromPlayerToEntity.Value = (this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToNpc>().HasValue ? this.SectorRangeFromPlayerToEntity<IInteractPlayerDiractionToNpc>().Value.UnPack() : null);
			break;
		}
		_o.Options = new List<IInteractOptionT>();
		for (int k = 0; k < OptionsLength; k++)
		{
			_o.Options.Add(Options(k).HasValue ? Options(k).Value.UnPack() : null);
		}
		_o.RandomInteract = (RandomInteract.HasValue ? RandomInteract.Value.UnPack() : null);
		_o.InteractDefaultIcon = InteractDefaultIcon;
		_o.InteractIcon = InteractIcon;
		_o.TurnAroundType = TurnAroundType;
		_o.IsWaitForTurnAroundComplete = IsWaitForTurnAroundComplete;
		_o.IsWaitForInteractComplete = IsWaitForInteractComplete;
		_o.PreFlow = (PreFlow.HasValue ? PreFlow.Value.UnPack() : null);
		_o.TidContent = TidContent;
		_o.InteractPointOffset = (InteractPointOffset.HasValue ? InteractPointOffset.Value.UnPack() : null);
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int l = 0; l < MatchRoleOptionLength; l++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(l);
			switch (MatchRoleOptionType(l))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(l).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(l).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(l).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(l).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(l).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(l).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.InteractAdditionalInfo = (InteractAdditionalInfo.HasValue ? InteractAdditionalInfo.Value.UnPack() : null);
		_o.PointIconConfig = (PointIconConfig.HasValue ? PointIconConfig.Value.UnPack() : null);
		_o.InteractCameraOffsetConfig = (InteractCameraOffsetConfig.HasValue ? InteractCameraOffsetConfig.Value.UnPack() : null);
		_o.InteractStyleType = new TInteractStyleUnion();
		_o.InteractStyleType.Type = InteractStyleTypeType;
		switch (InteractStyleTypeType)
		{
		case TInteractStyle.IInteractStyleDarkTideDropItem:
			_o.InteractStyleType.Value = (this.InteractStyleType<IInteractStyleDarkTideDropItem>().HasValue ? this.InteractStyleType<IInteractStyleDarkTideDropItem>().Value.UnPack() : null);
			break;
		case TInteractStyle.IInteractStyleEntityPart:
			_o.InteractStyleType.Value = (this.InteractStyleType<IInteractStyleEntityPart>().HasValue ? this.InteractStyleType<IInteractStyleEntityPart>().Value.UnPack() : null);
			break;
		case TInteractStyle.IInteractStylePanorama:
			_o.InteractStyleType.Value = (this.InteractStyleType<IInteractStylePanorama>().HasValue ? this.InteractStyleType<IInteractStylePanorama>().Value.UnPack() : null);
			break;
		}
		_o.InterruptMontageType = InterruptMontageType;
		_o.NotInterruptPlotModeLevelD = NotInterruptPlotModeLevelD;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractComponent> Pack(FlatBufferBuilder builder, IInteractComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset questIdsOffset = default;
		if (_o.QuestIds != null)
		{
			int[] data = _o.QuestIds.ToArray();
			questIdsOffset = CreateQuestIdsVector(builder, data);
		}
		Offset<IInteractScreenDetectShapeCircle> screenDetectLimitOffset = ((_o.ScreenDetectLimit == null) ? default(Offset<IInteractScreenDetectShapeCircle>) : IInteractScreenDetectShapeCircle.Pack(builder, _o.ScreenDetectLimit));
		VectorOffset rangesByTagsOffset = default;
		if (_o.RangesByTags != null)
		{
			Offset<IRangeByTag>[] array = new Offset<IRangeByTag>[_o.RangesByTags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRangeByTag.Pack(builder, _o.RangesByTags[i]);
			}
			rangesByTagsOffset = CreateRangesByTagsVector(builder, array);
		}
		Offset<IInteractSectorRange> sectorRangeOffset = ((_o.SectorRange == null) ? default(Offset<IInteractSectorRange>) : IInteractSectorRange.Pack(builder, _o.SectorRange));
		TInteractPlayerDiractionOption sectorRangeFromPlayerToEntity_type = ((_o.SectorRangeFromPlayerToEntity != null) ? _o.SectorRangeFromPlayerToEntity.Type : TInteractPlayerDiractionOption.NONE);
		int sectorRangeFromPlayerToEntityOffset = ((_o.SectorRangeFromPlayerToEntity != null) ? TInteractPlayerDiractionOptionUnion.Pack(builder, _o.SectorRangeFromPlayerToEntity) : 0);
		VectorOffset optionsOffset = default;
		if (_o.Options != null)
		{
			Offset<IInteractOption>[] array2 = new Offset<IInteractOption>[_o.Options.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IInteractOption.Pack(builder, _o.Options[j]);
			}
			optionsOffset = CreateOptionsVector(builder, array2);
		}
		Offset<IRandomInteract> randomInteractOffset = ((_o.RandomInteract == null) ? default(Offset<IRandomInteract>) : IRandomInteract.Pack(builder, _o.RandomInteract));
		Offset<IPlayFlow> preFlowOffset = ((_o.PreFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.PreFlow));
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		Offset<IVectorInfo> interactPointOffsetOffset = ((_o.InteractPointOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.InteractPointOffset));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array3 = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _o.MatchRoleOption[k].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array3);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array4 = new int[_o.MatchRoleOption.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[l]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array4);
		}
		Offset<IFishingPointAdditionalInfo> interactAdditionalInfoOffset = ((_o.InteractAdditionalInfo == null) ? default(Offset<IFishingPointAdditionalInfo>) : IFishingPointAdditionalInfo.Pack(builder, _o.InteractAdditionalInfo));
		Offset<IInteractPointIconConfig> pointIconConfigOffset = ((_o.PointIconConfig == null) ? default(Offset<IInteractPointIconConfig>) : IInteractPointIconConfig.Pack(builder, _o.PointIconConfig));
		Offset<IInteractCameraOffsetConfig> interactCameraOffsetConfigOffset = ((_o.InteractCameraOffsetConfig == null) ? default(Offset<IInteractCameraOffsetConfig>) : IInteractCameraOffsetConfig.Pack(builder, _o.InteractCameraOffsetConfig));
		TInteractStyle interactStyleType_type = ((_o.InteractStyleType != null) ? _o.InteractStyleType.Type : TInteractStyle.NONE);
		int interactStyleTypeOffset = ((_o.InteractStyleType != null) ? TInteractStyleUnion.Pack(builder, _o.InteractStyleType) : 0);
		return CreateIInteractComponent(builder, _o.Disabled, questIdsOffset, _o.Range, _o.ExitRange, _o.ForbiddenRange, screenDetectLimitOffset, rangesByTagsOffset, _o.DoIntactType, sectorRangeOffset, sectorRangeFromPlayerToEntity_type, sectorRangeFromPlayerToEntityOffset, optionsOffset, randomInteractOffset, _o.InteractDefaultIcon, _o.InteractIcon, _o.TurnAroundType, _o.IsWaitForTurnAroundComplete, _o.IsWaitForInteractComplete, preFlowOffset, tidContentOffset, interactPointOffsetOffset, matchRoleOption_typeOffset, matchRoleOptionOffset, interactAdditionalInfoOffset, pointIconConfigOffset, interactCameraOffsetConfigOffset, interactStyleType_type, interactStyleTypeOffset, _o.InterruptMontageType, _o.NotInterruptPlotModeLevelD, _o.NullMask);
	}
}
