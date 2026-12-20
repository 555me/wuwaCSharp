using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBaseInfoComponent : IFlatbufferObject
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

	public string TidName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsShowNameOnHead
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

	public IEntityCategory? Category
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityScanFunction? ScanFunction
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityScanFunction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HeadInfo
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ECamp Camp
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ECamp.Player;
			}
			return (ECamp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAoiLayer AoiLayer
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EAoiLayer.Default;
			}
			return (EAoiLayer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAoizRadius AoiZRadius
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EAoizRadius.Default;
			}
			return (EAoizRadius)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AoiGroupKey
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

	public bool IsAoiFitterPlatform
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

	public ICustomAoizRadius? CustomAoiZRadius
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomAoizRadius).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MapIcon
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PackId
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

	public string Occupation
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IHeadStateViewConfig? HeadStateViewConfig
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IHeadStateViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityPropertyId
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

	public int FocusPriority
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EOnlineInteractType OnlineInteractType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return EOnlineInteractType.HostOnly;
			}
			return (EOnlineInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NotAllowHidedByTargetRange
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ENpcDensity LowerNpcDensity
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return ENpcDensity.Middle;
			}
			return (ENpcDensity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataLayersLength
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

	public int ChildEntityIdsLength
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

	public bool IsOnlineStandalone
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

	public int SpecifiedOnlineStandaloneParentUidsLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EEntityUpdateStrategy EntityUpdateStrategy
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return EEntityUpdateStrategy.Custom;
			}
			return (EEntityUpdateStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMaterialUpdateStrategy MaterialUpdateStrategy
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return EMaterialUpdateStrategy.Custom;
			}
			return (EMaterialUpdateStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimeScaleModifyStrategy TimeScaleModifyStrategy
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return ETimeScaleModifyStrategy.Default;
			}
			return (ETimeScaleModifyStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEntityGravityConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityGravityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HeadInfoChangeConfigLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsForceDestroy
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITimeScaleConfig? TimeScaleConfig
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScaleConfig).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int EntityAttachPointListLength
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

	public int DelayDestroyDistance
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EClientEntityMark IsClientEntityFlag
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return EClientEntityMark.ServerEntity;
			}
			return (EClientEntityMark)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepAnimationRateWithShadow
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static IBaseInfoComponent GetRootAsIBaseInfoComponent(ByteBuffer _bb)
	{
		return GetRootAsIBaseInfoComponent(_bb, default);
	}

	public static IBaseInfoComponent GetRootAsIBaseInfoComponent(ByteBuffer _bb, IBaseInfoComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseInfoComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DataLayers(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int ChildEntityIds(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public string SpecifiedOnlineStandaloneParentUids(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IHeadInfoChangeData? HeadInfoChangeConfig(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(IHeadInfoChangeData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IEntityAttachPoint? EntityAttachPointList(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityAttachPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
