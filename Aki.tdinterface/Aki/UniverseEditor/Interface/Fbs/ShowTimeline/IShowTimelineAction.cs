using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EShowTimelineActionType ActionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EShowTimelineActionType.Skill;
			}
			return (EShowTimelineActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActionParam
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

	public TShowTimelineActionOption ActionDataType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TShowTimelineActionOption.NONE;
			}
			return (TShowTimelineActionOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IShowTimelineActionDisplayConfig? DisplayConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IShowTimelineActionDisplayConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IShowTimelineAction GetRootAsIShowTimelineAction(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineAction(_bb, default);
	}

	public static IShowTimelineAction GetRootAsIShowTimelineAction(ByteBuffer _bb, IShowTimelineAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ActionData<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IShowTimelineCastSkill ActionDataAsIShowTimelineCastSkill()
	{
		return this.ActionData<IShowTimelineCastSkill>().Value;
	}

	public IShowTimelineJump ActionDataAsIShowTimelineJump()
	{
		return this.ActionData<IShowTimelineJump>().Value;
	}

	public IShowTimelineSwitchRole ActionDataAsIShowTimelineSwitchRole()
	{
		return this.ActionData<IShowTimelineSwitchRole>().Value;
	}
}
