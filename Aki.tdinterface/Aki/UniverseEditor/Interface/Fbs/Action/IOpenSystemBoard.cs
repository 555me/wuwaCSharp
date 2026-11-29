using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSystemBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType SystemType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BoardId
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

	public string ActionMontage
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

	public int InputVarsTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InputVarsLength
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

	public string UiCameraName
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPhotographConfig? PhotographConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPhotographConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInformationViewConfig? InformationViewConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IInformationViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GramophoneId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool SetMapMusic
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool FadeInScreenWhenClose
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ESyncOpenSystemBoardFinishTiming SyncOpenSystemBoardFinishTiming
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return ESyncOpenSystemBoardFinishTiming.OpenFinished;
			}
			return (ESyncOpenSystemBoardFinishTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SeatsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PlotReviewJumpTipsNodeId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool WaitLoading
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITransitionPopupConfig? TransitionPopupConfig
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(ITransitionPopupConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FightPreparationEntityId
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FightPreparationUiCamera
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TInfrActivityBuildStageType InfrActivityBuildStageType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return TInfrActivityBuildStageType.NONE;
			}
			return (TInfrActivityBuildStageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMapConfig? MapConfig
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IMapConfig).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int TargetPhantomExhibitEntity
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TargetWeaponExhibitEntitiesLength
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

	public bool BlockAutoOpenUiAfterDungeon
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int GuessJokerLevel
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IPictureCaptionConfig? PictureCaptionConfig
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IPictureCaptionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TetrisBoardGameEntity
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TVillageInfrBuildType VillageInfrBuildStageType
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return TVillageInfrBuildType.NONE;
			}
			return (TVillageInfrBuildType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string VillageInfrDeliveryUiCamera
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IQuestBranchConfig? QuestBranchConfig
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestBranchConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWriteLetterConfig? WriteLetterConfig
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return default(IWriteLetterConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DollGrabShowcaseEntityId
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MechascoutMindSpaceTextKeysLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDeliverItemProbeCollectiblesConfig? DeliverItemProbeCollectiblesConfig
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return default(IDeliverItemProbeCollectiblesConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(74);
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

	public static IOpenSystemBoard GetRootAsIOpenSystemBoard(ByteBuffer _bb)
	{
		return GetRootAsIOpenSystemBoard(_bb, default);
	}

	public static IOpenSystemBoard GetRootAsIOpenSystemBoard(ByteBuffer _bb, IOpenSystemBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSystemBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionMontageBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetActionMontageArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TVarRef InputVarsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TVarRef.NONE;
		}
		return (TVarRef)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVarRef> GetInputVarsTypeBytes()
	{
		return __p.__vector_as_span<TVarRef>(10, 1);
	}

	public TVarRef[] GetInputVarsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVarRef[] array = new TVarRef[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVarRef)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? InputVars<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetUiCameraNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetUiCameraNameArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public int Seats(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSeatsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetSeatsArray()
	{
		return __p.__vector_as_array<int>(28);
	}

	public Span<byte> GetFightPreparationUiCameraBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetFightPreparationUiCameraArray()
	{
		return __p.__vector_as_array<byte>(38);
	}

	public TTable? InfrActivityBuildStage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInfrActivityInfrastructureStage InfrActivityBuildStageAsIInfrActivityInfrastructureStage()
	{
		return this.InfrActivityBuildStage<IInfrActivityInfrastructureStage>().Value;
	}

	public IInfrActivityRoadProcess InfrActivityBuildStageAsIInfrActivityRoadProcess()
	{
		return this.InfrActivityBuildStage<IInfrActivityRoadProcess>().Value;
	}

	public int TargetWeaponExhibitEntities(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetWeaponExhibitEntitiesBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetTargetWeaponExhibitEntitiesArray()
	{
		return __p.__vector_as_array<int>(48);
	}

	public TTable? VillageInfrBuildStage<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVillageInfrTreeProcess VillageInfrBuildStageAsIVillageInfrTreeProcess()
	{
		return this.VillageInfrBuildStage<IVillageInfrTreeProcess>().Value;
	}

	public IVillageInfrVillageLevel VillageInfrBuildStageAsIVillageInfrVillageLevel()
	{
		return this.VillageInfrBuildStage<IVillageInfrVillageLevel>().Value;
	}

	public Span<byte> GetVillageInfrDeliveryUiCameraBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetVillageInfrDeliveryUiCameraArray()
	{
		return __p.__vector_as_array<byte>(62);
	}

	public string MechascoutMindSpaceTextKeys(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IOpenSystemBoard> CreateIOpenSystemBoard(FlatBufferBuilder builder, ESystemType SystemType = ESystemType.Shop, int BoardId = 0, StringOffset ActionMontageOffset = default(StringOffset), VectorOffset InputVars_typeOffset = default(VectorOffset), VectorOffset InputVarsOffset = default(VectorOffset), StringOffset UiCameraNameOffset = default(StringOffset), Offset<IPhotographConfig> PhotographConfigOffset = default(Offset<IPhotographConfig>), Offset<IInformationViewConfig> InformationViewConfigOffset = default(Offset<IInformationViewConfig>), int GramophoneId = 0, bool SetMapMusic = false, bool FadeInScreenWhenClose = false, ESyncOpenSystemBoardFinishTiming SyncOpenSystemBoardFinishTiming = ESyncOpenSystemBoardFinishTiming.OpenFinished, VectorOffset SeatsOffset = default(VectorOffset), int PlotReviewJumpTipsNodeId = 0, bool WaitLoading = false, Offset<ITransitionPopupConfig> TransitionPopupConfigOffset = default(Offset<ITransitionPopupConfig>), int FightPreparationEntityId = 0, StringOffset FightPreparationUiCameraOffset = default(StringOffset), TInfrActivityBuildStageType InfrActivityBuildStage_type = TInfrActivityBuildStageType.NONE, int InfrActivityBuildStageOffset = 0, IMapConfigT MapConfig = null, int TargetPhantomExhibitEntity = 0, VectorOffset TargetWeaponExhibitEntitiesOffset = default(VectorOffset), bool BlockAutoOpenUiAfterDungeon = false, int GuessJokerLevel = 0, Offset<IPictureCaptionConfig> PictureCaptionConfigOffset = default(Offset<IPictureCaptionConfig>), int TetrisBoardGameEntity = 0, TVillageInfrBuildType VillageInfrBuildStage_type = TVillageInfrBuildType.NONE, int VillageInfrBuildStageOffset = 0, StringOffset VillageInfrDeliveryUiCameraOffset = default(StringOffset), Offset<IQuestBranchConfig> QuestBranchConfigOffset = default(Offset<IQuestBranchConfig>), Offset<IWriteLetterConfig> WriteLetterConfigOffset = default(Offset<IWriteLetterConfig>), int DollGrabShowcaseEntityId = 0, VectorOffset MechascoutMindSpaceTextKeysOffset = default(VectorOffset), Offset<IDeliverItemProbeCollectiblesConfig> DeliverItemProbeCollectiblesConfigOffset = default(Offset<IDeliverItemProbeCollectiblesConfig>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(36);
		AddDeliverItemProbeCollectiblesConfig(builder, DeliverItemProbeCollectiblesConfigOffset);
		AddMechascoutMindSpaceTextKeys(builder, MechascoutMindSpaceTextKeysOffset);
		AddDollGrabShowcaseEntityId(builder, DollGrabShowcaseEntityId);
		AddWriteLetterConfig(builder, WriteLetterConfigOffset);
		AddQuestBranchConfig(builder, QuestBranchConfigOffset);
		AddVillageInfrDeliveryUiCamera(builder, VillageInfrDeliveryUiCameraOffset);
		AddVillageInfrBuildStage(builder, VillageInfrBuildStageOffset);
		AddTetrisBoardGameEntity(builder, TetrisBoardGameEntity);
		AddPictureCaptionConfig(builder, PictureCaptionConfigOffset);
		AddGuessJokerLevel(builder, GuessJokerLevel);
		AddTargetWeaponExhibitEntities(builder, TargetWeaponExhibitEntitiesOffset);
		AddTargetPhantomExhibitEntity(builder, TargetPhantomExhibitEntity);
		AddMapConfig(builder, IMapConfig.Pack(builder, MapConfig));
		AddInfrActivityBuildStage(builder, InfrActivityBuildStageOffset);
		AddFightPreparationUiCamera(builder, FightPreparationUiCameraOffset);
		AddFightPreparationEntityId(builder, FightPreparationEntityId);
		AddTransitionPopupConfig(builder, TransitionPopupConfigOffset);
		AddPlotReviewJumpTipsNodeId(builder, PlotReviewJumpTipsNodeId);
		AddSeats(builder, SeatsOffset);
		AddGramophoneId(builder, GramophoneId);
		AddInformationViewConfig(builder, InformationViewConfigOffset);
		AddPhotographConfig(builder, PhotographConfigOffset);
		AddUiCameraName(builder, UiCameraNameOffset);
		AddInputVars(builder, InputVarsOffset);
		AddInputVarsType(builder, InputVars_typeOffset);
		AddActionMontage(builder, ActionMontageOffset);
		AddBoardId(builder, BoardId);
		AddNullMask(builder, NullMask);
		AddVillageInfrBuildStageType(builder, VillageInfrBuildStage_type);
		AddBlockAutoOpenUiAfterDungeon(builder, BlockAutoOpenUiAfterDungeon);
		AddInfrActivityBuildStageType(builder, InfrActivityBuildStage_type);
		AddWaitLoading(builder, WaitLoading);
		AddSyncOpenSystemBoardFinishTiming(builder, SyncOpenSystemBoardFinishTiming);
		AddFadeInScreenWhenClose(builder, FadeInScreenWhenClose);
		AddSetMapMusic(builder, SetMapMusic);
		AddSystemType(builder, SystemType);
		return EndIOpenSystemBoard(builder);
	}

	public static void StartIOpenSystemBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(36);
	}

	public static void AddSystemType(FlatBufferBuilder builder, ESystemType systemType)
	{
		builder.AddByte(0, (byte)systemType, (byte)0);
	}

	public static void AddBoardId(FlatBufferBuilder builder, int boardId)
	{
		builder.AddInt(1, boardId, 0);
	}

	public static void AddActionMontage(FlatBufferBuilder builder, StringOffset actionMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actionMontageOffset.Value, 0);
	}

	public static void AddInputVarsType(FlatBufferBuilder builder, VectorOffset inputVarsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, inputVarsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateInputVarsTypeVector(FlatBufferBuilder builder, TVarRef[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsTypeVectorBlock(FlatBufferBuilder builder, TVarRef[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVarRef>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVarRef> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVarRef>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVarRef>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInputVarsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddInputVars(FlatBufferBuilder builder, VectorOffset inputVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, inputVarsOffset.Value, 0);
	}

	public static VectorOffset CreateInputVarsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInputVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInputVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUiCameraName(FlatBufferBuilder builder, StringOffset uiCameraNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, uiCameraNameOffset.Value, 0);
	}

	public static void AddPhotographConfig(FlatBufferBuilder builder, Offset<IPhotographConfig> photographConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, photographConfigOffset.Value, 0);
	}

	public static void AddInformationViewConfig(FlatBufferBuilder builder, Offset<IInformationViewConfig> informationViewConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, informationViewConfigOffset.Value, 0);
	}

	public static void AddGramophoneId(FlatBufferBuilder builder, int gramophoneId)
	{
		builder.AddInt(8, gramophoneId, 0);
	}

	public static void AddSetMapMusic(FlatBufferBuilder builder, bool setMapMusic)
	{
		builder.AddBool(9, setMapMusic, false);
	}

	public static void AddFadeInScreenWhenClose(FlatBufferBuilder builder, bool fadeInScreenWhenClose)
	{
		builder.AddBool(10, fadeInScreenWhenClose, false);
	}

	public static void AddSyncOpenSystemBoardFinishTiming(FlatBufferBuilder builder, ESyncOpenSystemBoardFinishTiming syncOpenSystemBoardFinishTiming)
	{
		builder.AddByte(11, (byte)syncOpenSystemBoardFinishTiming, (byte)0);
	}

	public static void AddSeats(FlatBufferBuilder builder, VectorOffset seatsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, seatsOffset.Value, 0);
	}

	public static VectorOffset CreateSeatsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSeatsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSeatsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSeatsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSeatsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPlotReviewJumpTipsNodeId(FlatBufferBuilder builder, int plotReviewJumpTipsNodeId)
	{
		builder.AddInt(13, plotReviewJumpTipsNodeId, 0);
	}

	public static void AddWaitLoading(FlatBufferBuilder builder, bool waitLoading)
	{
		builder.AddBool(14, waitLoading, false);
	}

	public static void AddTransitionPopupConfig(FlatBufferBuilder builder, Offset<ITransitionPopupConfig> transitionPopupConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, transitionPopupConfigOffset.Value, 0);
	}

	public static void AddFightPreparationEntityId(FlatBufferBuilder builder, int fightPreparationEntityId)
	{
		builder.AddInt(16, fightPreparationEntityId, 0);
	}

	public static void AddFightPreparationUiCamera(FlatBufferBuilder builder, StringOffset fightPreparationUiCameraOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, fightPreparationUiCameraOffset.Value, 0);
	}

	public static void AddInfrActivityBuildStageType(FlatBufferBuilder builder, TInfrActivityBuildStageType infrActivityBuildStageType)
	{
		builder.AddByte(18, (byte)infrActivityBuildStageType, (byte)0);
	}

	public static void AddInfrActivityBuildStage(FlatBufferBuilder builder, int infrActivityBuildStageOffset)
	{
		builder.AddOffset(19, infrActivityBuildStageOffset, 0);
	}

	public static void AddMapConfig(FlatBufferBuilder builder, Offset<IMapConfig> mapConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(20, mapConfigOffset.Value, 0);
	}

	public static void AddTargetPhantomExhibitEntity(FlatBufferBuilder builder, int targetPhantomExhibitEntity)
	{
		builder.AddInt(21, targetPhantomExhibitEntity, 0);
	}

	public static void AddTargetWeaponExhibitEntities(FlatBufferBuilder builder, VectorOffset targetWeaponExhibitEntitiesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, targetWeaponExhibitEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateTargetWeaponExhibitEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetWeaponExhibitEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetWeaponExhibitEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetWeaponExhibitEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetWeaponExhibitEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBlockAutoOpenUiAfterDungeon(FlatBufferBuilder builder, bool blockAutoOpenUiAfterDungeon)
	{
		builder.AddBool(23, blockAutoOpenUiAfterDungeon, false);
	}

	public static void AddGuessJokerLevel(FlatBufferBuilder builder, int guessJokerLevel)
	{
		builder.AddInt(24, guessJokerLevel, 0);
	}

	public static void AddPictureCaptionConfig(FlatBufferBuilder builder, Offset<IPictureCaptionConfig> pictureCaptionConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, pictureCaptionConfigOffset.Value, 0);
	}

	public static void AddTetrisBoardGameEntity(FlatBufferBuilder builder, int tetrisBoardGameEntity)
	{
		builder.AddInt(26, tetrisBoardGameEntity, 0);
	}

	public static void AddVillageInfrBuildStageType(FlatBufferBuilder builder, TVillageInfrBuildType villageInfrBuildStageType)
	{
		builder.AddByte(27, (byte)villageInfrBuildStageType, (byte)0);
	}

	public static void AddVillageInfrBuildStage(FlatBufferBuilder builder, int villageInfrBuildStageOffset)
	{
		builder.AddOffset(28, villageInfrBuildStageOffset, 0);
	}

	public static void AddVillageInfrDeliveryUiCamera(FlatBufferBuilder builder, StringOffset villageInfrDeliveryUiCameraOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, villageInfrDeliveryUiCameraOffset.Value, 0);
	}

	public static void AddQuestBranchConfig(FlatBufferBuilder builder, Offset<IQuestBranchConfig> questBranchConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, questBranchConfigOffset.Value, 0);
	}

	public static void AddWriteLetterConfig(FlatBufferBuilder builder, Offset<IWriteLetterConfig> writeLetterConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, writeLetterConfigOffset.Value, 0);
	}

	public static void AddDollGrabShowcaseEntityId(FlatBufferBuilder builder, int dollGrabShowcaseEntityId)
	{
		builder.AddInt(32, dollGrabShowcaseEntityId, 0);
	}

	public static void AddMechascoutMindSpaceTextKeys(FlatBufferBuilder builder, VectorOffset mechascoutMindSpaceTextKeysOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, mechascoutMindSpaceTextKeysOffset.Value, 0);
	}

	public static VectorOffset CreateMechascoutMindSpaceTextKeysVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMechascoutMindSpaceTextKeysVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMechascoutMindSpaceTextKeysVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMechascoutMindSpaceTextKeysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMechascoutMindSpaceTextKeysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDeliverItemProbeCollectiblesConfig(FlatBufferBuilder builder, Offset<IDeliverItemProbeCollectiblesConfig> deliverItemProbeCollectiblesConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(34, deliverItemProbeCollectiblesConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(35, nullMask, (ushort)0);
	}

	public static Offset<IOpenSystemBoard> EndIOpenSystemBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSystemBoard>(builder.EndTable());
	}

	public IOpenSystemBoardT UnPack()
	{
		IOpenSystemBoardT openSystemBoardT = new IOpenSystemBoardT();
		UnPackTo(openSystemBoardT);
		return openSystemBoardT;
	}

	public void UnPackTo(IOpenSystemBoardT _o)
	{
		_o.SystemType = SystemType;
		_o.BoardId = BoardId;
		_o.ActionMontage = ActionMontage;
		_o.InputVars = new List<TVarRefUnion>();
		for (int i = 0; i < InputVarsLength; i++)
		{
			TVarRefUnion tVarRefUnion = new TVarRefUnion();
			tVarRefUnion.Type = InputVarsType(i);
			switch (InputVarsType(i))
			{
			case TVarRef.IConstVarRef:
				tVarRefUnion.Value = (this.InputVars<IConstVarRef>(i).HasValue ? this.InputVars<IConstVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.IGlobalVarRef:
				tVarRefUnion.Value = (this.InputVars<IGlobalVarRef>(i).HasValue ? this.InputVars<IGlobalVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.IOtherVarRef:
				tVarRefUnion.Value = (this.InputVars<IOtherVarRef>(i).HasValue ? this.InputVars<IOtherVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.ISelfVarRef:
				tVarRefUnion.Value = (this.InputVars<ISelfVarRef>(i).HasValue ? this.InputVars<ISelfVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.ISystemVarRef:
				tVarRefUnion.Value = (this.InputVars<ISystemVarRef>(i).HasValue ? this.InputVars<ISystemVarRef>(i).Value.UnPack() : null);
				break;
			}
			_o.InputVars.Add(tVarRefUnion);
		}
		_o.UiCameraName = UiCameraName;
		_o.PhotographConfig = (PhotographConfig.HasValue ? PhotographConfig.Value.UnPack() : null);
		_o.InformationViewConfig = (InformationViewConfig.HasValue ? InformationViewConfig.Value.UnPack() : null);
		_o.GramophoneId = GramophoneId;
		_o.SetMapMusic = SetMapMusic;
		_o.FadeInScreenWhenClose = FadeInScreenWhenClose;
		_o.SyncOpenSystemBoardFinishTiming = SyncOpenSystemBoardFinishTiming;
		_o.Seats = new List<int>();
		for (int j = 0; j < SeatsLength; j++)
		{
			_o.Seats.Add(Seats(j));
		}
		_o.PlotReviewJumpTipsNodeId = PlotReviewJumpTipsNodeId;
		_o.WaitLoading = WaitLoading;
		_o.TransitionPopupConfig = (TransitionPopupConfig.HasValue ? TransitionPopupConfig.Value.UnPack() : null);
		_o.FightPreparationEntityId = FightPreparationEntityId;
		_o.FightPreparationUiCamera = FightPreparationUiCamera;
		_o.InfrActivityBuildStage = new TInfrActivityBuildStageTypeUnion();
		_o.InfrActivityBuildStage.Type = InfrActivityBuildStageType;
		switch (InfrActivityBuildStageType)
		{
		case TInfrActivityBuildStageType.IInfrActivityInfrastructureStage:
			_o.InfrActivityBuildStage.Value = (this.InfrActivityBuildStage<IInfrActivityInfrastructureStage>().HasValue ? this.InfrActivityBuildStage<IInfrActivityInfrastructureStage>().Value.UnPack() : null);
			break;
		case TInfrActivityBuildStageType.IInfrActivityRoadProcess:
			_o.InfrActivityBuildStage.Value = (this.InfrActivityBuildStage<IInfrActivityRoadProcess>().HasValue ? this.InfrActivityBuildStage<IInfrActivityRoadProcess>().Value.UnPack() : null);
			break;
		}
		_o.MapConfig = (MapConfig.HasValue ? MapConfig.Value.UnPack() : null);
		_o.TargetPhantomExhibitEntity = TargetPhantomExhibitEntity;
		_o.TargetWeaponExhibitEntities = new List<int>();
		for (int k = 0; k < TargetWeaponExhibitEntitiesLength; k++)
		{
			_o.TargetWeaponExhibitEntities.Add(TargetWeaponExhibitEntities(k));
		}
		_o.BlockAutoOpenUiAfterDungeon = BlockAutoOpenUiAfterDungeon;
		_o.GuessJokerLevel = GuessJokerLevel;
		_o.PictureCaptionConfig = (PictureCaptionConfig.HasValue ? PictureCaptionConfig.Value.UnPack() : null);
		_o.TetrisBoardGameEntity = TetrisBoardGameEntity;
		_o.VillageInfrBuildStage = new TVillageInfrBuildTypeUnion();
		_o.VillageInfrBuildStage.Type = VillageInfrBuildStageType;
		switch (VillageInfrBuildStageType)
		{
		case TVillageInfrBuildType.IVillageInfrTreeProcess:
			_o.VillageInfrBuildStage.Value = (this.VillageInfrBuildStage<IVillageInfrTreeProcess>().HasValue ? this.VillageInfrBuildStage<IVillageInfrTreeProcess>().Value.UnPack() : null);
			break;
		case TVillageInfrBuildType.IVillageInfrVillageLevel:
			_o.VillageInfrBuildStage.Value = (this.VillageInfrBuildStage<IVillageInfrVillageLevel>().HasValue ? this.VillageInfrBuildStage<IVillageInfrVillageLevel>().Value.UnPack() : null);
			break;
		}
		_o.VillageInfrDeliveryUiCamera = VillageInfrDeliveryUiCamera;
		_o.QuestBranchConfig = (QuestBranchConfig.HasValue ? QuestBranchConfig.Value.UnPack() : null);
		_o.WriteLetterConfig = (WriteLetterConfig.HasValue ? WriteLetterConfig.Value.UnPack() : null);
		_o.DollGrabShowcaseEntityId = DollGrabShowcaseEntityId;
		_o.MechascoutMindSpaceTextKeys = new List<string>();
		for (int l = 0; l < MechascoutMindSpaceTextKeysLength; l++)
		{
			_o.MechascoutMindSpaceTextKeys.Add(MechascoutMindSpaceTextKeys(l));
		}
		_o.DeliverItemProbeCollectiblesConfig = (DeliverItemProbeCollectiblesConfig.HasValue ? DeliverItemProbeCollectiblesConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenSystemBoard> Pack(FlatBufferBuilder builder, IOpenSystemBoardT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actionMontageOffset = ((_o.ActionMontage == null) ? default(StringOffset) : builder.CreateString(_o.ActionMontage));
		VectorOffset inputVars_typeOffset = default;
		if (_o.InputVars != null)
		{
			TVarRef[] array = new TVarRef[_o.InputVars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.InputVars[i].Type;
			}
			inputVars_typeOffset = CreateInputVarsTypeVector(builder, array);
		}
		VectorOffset inputVarsOffset = default;
		if (_o.InputVars != null)
		{
			int[] array2 = new int[_o.InputVars.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TVarRefUnion.Pack(builder, _o.InputVars[j]);
			}
			inputVarsOffset = CreateInputVarsVector(builder, array2);
		}
		StringOffset uiCameraNameOffset = ((_o.UiCameraName == null) ? default(StringOffset) : builder.CreateString(_o.UiCameraName));
		Offset<IPhotographConfig> photographConfigOffset = ((_o.PhotographConfig == null) ? default(Offset<IPhotographConfig>) : IPhotographConfig.Pack(builder, _o.PhotographConfig));
		Offset<IInformationViewConfig> informationViewConfigOffset = ((_o.InformationViewConfig == null) ? default(Offset<IInformationViewConfig>) : IInformationViewConfig.Pack(builder, _o.InformationViewConfig));
		VectorOffset seatsOffset = default;
		if (_o.Seats != null)
		{
			int[] data = _o.Seats.ToArray();
			seatsOffset = CreateSeatsVector(builder, data);
		}
		Offset<ITransitionPopupConfig> transitionPopupConfigOffset = ((_o.TransitionPopupConfig == null) ? default(Offset<ITransitionPopupConfig>) : ITransitionPopupConfig.Pack(builder, _o.TransitionPopupConfig));
		StringOffset fightPreparationUiCameraOffset = ((_o.FightPreparationUiCamera == null) ? default(StringOffset) : builder.CreateString(_o.FightPreparationUiCamera));
		TInfrActivityBuildStageType infrActivityBuildStage_type = ((_o.InfrActivityBuildStage != null) ? _o.InfrActivityBuildStage.Type : TInfrActivityBuildStageType.NONE);
		int infrActivityBuildStageOffset = ((_o.InfrActivityBuildStage != null) ? TInfrActivityBuildStageTypeUnion.Pack(builder, _o.InfrActivityBuildStage) : 0);
		VectorOffset targetWeaponExhibitEntitiesOffset = default;
		if (_o.TargetWeaponExhibitEntities != null)
		{
			int[] data2 = _o.TargetWeaponExhibitEntities.ToArray();
			targetWeaponExhibitEntitiesOffset = CreateTargetWeaponExhibitEntitiesVector(builder, data2);
		}
		Offset<IPictureCaptionConfig> pictureCaptionConfigOffset = ((_o.PictureCaptionConfig == null) ? default(Offset<IPictureCaptionConfig>) : IPictureCaptionConfig.Pack(builder, _o.PictureCaptionConfig));
		TVillageInfrBuildType villageInfrBuildStage_type = ((_o.VillageInfrBuildStage != null) ? _o.VillageInfrBuildStage.Type : TVillageInfrBuildType.NONE);
		int villageInfrBuildStageOffset = ((_o.VillageInfrBuildStage != null) ? TVillageInfrBuildTypeUnion.Pack(builder, _o.VillageInfrBuildStage) : 0);
		StringOffset villageInfrDeliveryUiCameraOffset = ((_o.VillageInfrDeliveryUiCamera == null) ? default(StringOffset) : builder.CreateString(_o.VillageInfrDeliveryUiCamera));
		Offset<IQuestBranchConfig> questBranchConfigOffset = ((_o.QuestBranchConfig == null) ? default(Offset<IQuestBranchConfig>) : IQuestBranchConfig.Pack(builder, _o.QuestBranchConfig));
		Offset<IWriteLetterConfig> writeLetterConfigOffset = ((_o.WriteLetterConfig == null) ? default(Offset<IWriteLetterConfig>) : IWriteLetterConfig.Pack(builder, _o.WriteLetterConfig));
		VectorOffset mechascoutMindSpaceTextKeysOffset = default;
		if (_o.MechascoutMindSpaceTextKeys != null)
		{
			StringOffset[] array3 = new StringOffset[_o.MechascoutMindSpaceTextKeys.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.MechascoutMindSpaceTextKeys[k]);
			}
			mechascoutMindSpaceTextKeysOffset = CreateMechascoutMindSpaceTextKeysVector(builder, array3);
		}
		Offset<IDeliverItemProbeCollectiblesConfig> deliverItemProbeCollectiblesConfigOffset = ((_o.DeliverItemProbeCollectiblesConfig == null) ? default(Offset<IDeliverItemProbeCollectiblesConfig>) : IDeliverItemProbeCollectiblesConfig.Pack(builder, _o.DeliverItemProbeCollectiblesConfig));
		return CreateIOpenSystemBoard(builder, _o.SystemType, _o.BoardId, actionMontageOffset, inputVars_typeOffset, inputVarsOffset, uiCameraNameOffset, photographConfigOffset, informationViewConfigOffset, _o.GramophoneId, _o.SetMapMusic, _o.FadeInScreenWhenClose, _o.SyncOpenSystemBoardFinishTiming, seatsOffset, _o.PlotReviewJumpTipsNodeId, _o.WaitLoading, transitionPopupConfigOffset, _o.FightPreparationEntityId, fightPreparationUiCameraOffset, infrActivityBuildStage_type, infrActivityBuildStageOffset, _o.MapConfig, _o.TargetPhantomExhibitEntity, targetWeaponExhibitEntitiesOffset, _o.BlockAutoOpenUiAfterDungeon, _o.GuessJokerLevel, pictureCaptionConfigOffset, _o.TetrisBoardGameEntity, villageInfrBuildStage_type, villageInfrBuildStageOffset, villageInfrDeliveryUiCameraOffset, questBranchConfigOffset, writeLetterConfigOffset, _o.DollGrabShowcaseEntityId, mechascoutMindSpaceTextKeysOffset, deliverItemProbeCollectiblesConfigOffset, _o.NullMask);
	}
}
