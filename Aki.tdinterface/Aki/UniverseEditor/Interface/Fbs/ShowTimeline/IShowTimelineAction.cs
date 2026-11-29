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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IShowTimelineAction> CreateIShowTimelineAction(FlatBufferBuilder builder, EShowTimelineType Type = EShowTimelineType.Checkpoint, EShowTimelineActionType ActionType = EShowTimelineActionType.Skill, int ActionParam = 0, TShowTimelineActionOption ActionData_type = TShowTimelineActionOption.NONE, int ActionDataOffset = 0, Offset<IShowTimelineActionDisplayConfig> DisplayConfigOffset = default(Offset<IShowTimelineActionDisplayConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDisplayConfig(builder, DisplayConfigOffset);
		AddActionData(builder, ActionDataOffset);
		AddActionParam(builder, ActionParam);
		AddActionDataType(builder, ActionData_type);
		AddActionType(builder, ActionType);
		AddType(builder, Type);
		return EndIShowTimelineAction(builder);
	}

	public static void StartIShowTimelineAction(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActionType(FlatBufferBuilder builder, EShowTimelineActionType actionType)
	{
		builder.AddByte(1, (byte)actionType, (byte)0);
	}

	public static void AddActionParam(FlatBufferBuilder builder, int actionParam)
	{
		builder.AddInt(2, actionParam, 0);
	}

	public static void AddActionDataType(FlatBufferBuilder builder, TShowTimelineActionOption actionDataType)
	{
		builder.AddByte(3, (byte)actionDataType, (byte)0);
	}

	public static void AddActionData(FlatBufferBuilder builder, int actionDataOffset)
	{
		builder.AddOffset(4, actionDataOffset, 0);
	}

	public static void AddDisplayConfig(FlatBufferBuilder builder, Offset<IShowTimelineActionDisplayConfig> displayConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, displayConfigOffset.Value, 0);
	}

	public static Offset<IShowTimelineAction> EndIShowTimelineAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineAction>(builder.EndTable());
	}

	public IShowTimelineActionT UnPack()
	{
		IShowTimelineActionT showTimelineActionT = new IShowTimelineActionT();
		UnPackTo(showTimelineActionT);
		return showTimelineActionT;
	}

	public void UnPackTo(IShowTimelineActionT _o)
	{
		_o.Type = Type;
		_o.ActionType = ActionType;
		_o.ActionParam = ActionParam;
		_o.ActionData = new TShowTimelineActionOptionUnion();
		_o.ActionData.Type = ActionDataType;
		switch (ActionDataType)
		{
		case TShowTimelineActionOption.IShowTimelineCastSkill:
			_o.ActionData.Value = (this.ActionData<IShowTimelineCastSkill>().HasValue ? this.ActionData<IShowTimelineCastSkill>().Value.UnPack() : null);
			break;
		case TShowTimelineActionOption.IShowTimelineJump:
			_o.ActionData.Value = (this.ActionData<IShowTimelineJump>().HasValue ? this.ActionData<IShowTimelineJump>().Value.UnPack() : null);
			break;
		case TShowTimelineActionOption.IShowTimelineSwitchRole:
			_o.ActionData.Value = (this.ActionData<IShowTimelineSwitchRole>().HasValue ? this.ActionData<IShowTimelineSwitchRole>().Value.UnPack() : null);
			break;
		}
		_o.DisplayConfig = (DisplayConfig.HasValue ? DisplayConfig.Value.UnPack() : null);
	}

	public static Offset<IShowTimelineAction> Pack(FlatBufferBuilder builder, IShowTimelineActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TShowTimelineActionOption actionData_type = ((_o.ActionData != null) ? _o.ActionData.Type : TShowTimelineActionOption.NONE);
		int actionDataOffset = ((_o.ActionData != null) ? TShowTimelineActionOptionUnion.Pack(builder, _o.ActionData) : 0);
		Offset<IShowTimelineActionDisplayConfig> displayConfigOffset = ((_o.DisplayConfig == null) ? default(Offset<IShowTimelineActionDisplayConfig>) : IShowTimelineActionDisplayConfig.Pack(builder, _o.DisplayConfig));
		return CreateIShowTimelineAction(builder, _o.Type, _o.ActionType, _o.ActionParam, actionData_type, actionDataOffset, displayConfigOffset);
	}
}
