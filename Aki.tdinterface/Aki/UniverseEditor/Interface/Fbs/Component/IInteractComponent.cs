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

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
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

	public IInteractStyleEntityPart InteractStyleTypeAsIInteractStyleEntityPart()
	{
		return this.InteractStyleType<IInteractStyleEntityPart>().Value;
	}

	public IInteractStylePanorama InteractStyleTypeAsIInteractStylePanorama()
	{
		return this.InteractStyleType<IInteractStylePanorama>().Value;
	}
}
