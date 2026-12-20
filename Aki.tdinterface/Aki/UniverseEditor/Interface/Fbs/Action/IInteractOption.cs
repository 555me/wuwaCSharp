using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Guid
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TInteractOption TypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInteractOption.NONE;
			}
			return (TInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EInteractIcon Icon
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EInteractIcon.Dialog;
			}
			return (EInteractIcon)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IInteractIconStyleVisionSetSelect? IconStyleType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractIconStyleVisionSetSelect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidContent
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

	public IVectorInfo? InteractPointOffset
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractOptionConfirmBox? ConfirmBox
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractOptionConfirmBox).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EInteractUniqueness UniquenessTest
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EInteractUniqueness.Closest;
			}
			return (EInteractUniqueness)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDoInteract DoIntactType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return EDoInteract.Direct;
			}
			return (EDoInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Range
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

	public IDurationInteract? Duration
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IDurationInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOptionLockTip? OptionLockTip
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IOptionLockTip).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int OptionLockTypeListLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OptionUnlockTypeListLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ILongPressInteractConfig? LongPressInteractConfig
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressInteractConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool KeepInRecall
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IInteractOption GetRootAsIInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIInteractOption(_bb, default);
	}

	public static IInteractOption GetRootAsIInteractOption(ByteBuffer _bb, IInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractActions TypeAsIInteractActions()
	{
		return this.Type<IInteractActions>().Value;
	}

	public IInteractFlow TypeAsIInteractFlow()
	{
		return this.Type<IInteractFlow>().Value;
	}

	public EOptionLockType OptionLockTypeList(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return EOptionLockType.OnMotor;
		}
		return (EOptionLockType)__p.bb.Get(__p.__vector(num) + j);
	}

	public EOptionUnlockType OptionUnlockTypeList(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return EOptionUnlockType.OnMecha;
		}
		return (EOptionUnlockType)__p.bb.Get(__p.__vector(num) + j);
	}
}
