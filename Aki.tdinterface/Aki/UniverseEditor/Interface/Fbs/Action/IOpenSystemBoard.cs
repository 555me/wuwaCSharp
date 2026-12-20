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

	public INewspaperConfig? NewspaperConfig
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return default(INewspaperConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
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

	public TVarRef InputVarsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TVarRef.NONE;
		}
		return (TVarRef)__p.bb.Get(__p.__vector(num) + j);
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

	public int Seats(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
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

	public string MechascoutMindSpaceTextKeys(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
