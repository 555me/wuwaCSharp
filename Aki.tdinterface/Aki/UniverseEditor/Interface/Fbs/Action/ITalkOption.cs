using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTalkOption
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

	public int TextId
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

	public int PlotLineId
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

	public string PlotLineKey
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

	public int Icon
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IChangeIcon? ChangeIcon
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeIcon).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool ReadMarkEnabled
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

	public int ActionsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ETalkOptionStyle OptionStyle
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ETalkOptionStyle.Default;
			}
			return (ETalkOptionStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTalkOptionPreCondition PreConditionType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TTalkOptionPreCondition.NONE;
			}
			return (TTalkOptionPreCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool _Folded
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEditFlag _EditFlag
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return EEditFlag.Add;
			}
			return (EEditFlag)__p.bb.Get(num + __p.bb_pos);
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

	public TTalkOptionParam TypeParamsType
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return TTalkOptionParam.NONE;
			}
			return (TTalkOptionParam)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool HiddenOption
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

	public ITalkOptionFocusPerformance? FocusPerformance
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkOptionFocusPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static ITalkOption GetRootAsITalkOption(ByteBuffer _bb)
	{
		return GetRootAsITalkOption(_bb, default);
	}

	public static ITalkOption GetRootAsITalkOption(ByteBuffer _bb, ITalkOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? PreCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkOptionCondition PreConditionAsITalkOptionCondition()
	{
		return this.PreCondition<ITalkOptionCondition>().Value;
	}

	public ITalkOptionFirstSelect PreConditionAsITalkOptionFirstSelect()
	{
		return this.PreCondition<ITalkOptionFirstSelect>().Value;
	}

	public ITalkOptionPreOption PreConditionAsITalkOptionPreOption()
	{
		return this.PreCondition<ITalkOptionPreOption>().Value;
	}

	public ITalkOptionSystemCondition PreConditionAsITalkOptionSystemCondition()
	{
		return this.PreCondition<ITalkOptionSystemCondition>().Value;
	}

	public TTable? TypeParams<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITalkOptionPhoneMessageEmoji TypeParamsAsITalkOptionPhoneMessageEmoji()
	{
		return this.TypeParams<ITalkOptionPhoneMessageEmoji>().Value;
	}

	public ITalkOptionQteFailed TypeParamsAsITalkOptionQteFailed()
	{
		return this.TypeParams<ITalkOptionQteFailed>().Value;
	}

	public ITalkOptionQteFailedDelayExec TypeParamsAsITalkOptionQteFailedDelayExec()
	{
		return this.TypeParams<ITalkOptionQteFailedDelayExec>().Value;
	}

	public ITalkOptionQteSucceed TypeParamsAsITalkOptionQteSucceed()
	{
		return this.TypeParams<ITalkOptionQteSucceed>().Value;
	}

	public ITalkOptionQteSucceedDelayExec TypeParamsAsITalkOptionQteSucceedDelayExec()
	{
		return this.TypeParams<ITalkOptionQteSucceedDelayExec>().Value;
	}

	public ITalkOptionRogueRandomEvent TypeParamsAsITalkOptionRogueRandomEvent()
	{
		return this.TypeParams<ITalkOptionRogueRandomEvent>().Value;
	}

	public ITalkOptionVisualNovel TypeParamsAsITalkOptionVisualNovel()
	{
		return this.TypeParams<ITalkOptionVisualNovel>().Value;
	}
}
