using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IShowUiCondition : IFlatbufferObject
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

	public TShowUi UiTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TShowUi.NONE;
			}
			return (TShowUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepUiOpen
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IShowUiCondition GetRootAsIShowUiCondition(ByteBuffer _bb)
	{
		return GetRootAsIShowUiCondition(_bb, default);
	}

	public static IShowUiCondition GetRootAsIShowUiCondition(ByteBuffer _bb, IShowUiCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowUiCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICiacconaAvgBoard UiTypeAsICiacconaAvgBoard()
	{
		return this.UiType<ICiacconaAvgBoard>().Value;
	}

	public IInformationView UiTypeAsIInformationView()
	{
		return this.UiType<IInformationView>().Value;
	}

	public IItemObtain UiTypeAsIItemObtain()
	{
		return this.UiType<IItemObtain>().Value;
	}

	public IMowBuffDistribute UiTypeAsIMowBuffDistribute()
	{
		return this.UiType<IMowBuffDistribute>().Value;
	}

	public IPermanentRogueUi UiTypeAsIPermanentRogueUi()
	{
		return this.UiType<IPermanentRogueUi>().Value;
	}

	public IRogueAbilitySelect UiTypeAsIRogueAbilitySelect()
	{
		return this.UiType<IRogueAbilitySelect>().Value;
	}

	public IRogueRandomEvent UiTypeAsIRogueRandomEvent()
	{
		return this.UiType<IRogueRandomEvent>().Value;
	}

	public IRoleSkinTrialActivities UiTypeAsIRoleSkinTrialActivities()
	{
		return this.UiType<IRoleSkinTrialActivities>().Value;
	}

	public IRoleTrialActivities UiTypeAsIRoleTrialActivities()
	{
		return this.UiType<IRoleTrialActivities>().Value;
	}

	public IShowUiAll UiTypeAsIShowUiAll()
	{
		return this.UiType<IShowUiAll>().Value;
	}

	public IShowUiCook UiTypeAsIShowUiCook()
	{
		return this.UiType<IShowUiCook>().Value;
	}

	public IShowUiForging UiTypeAsIShowUiForging()
	{
		return this.UiType<IShowUiForging>().Value;
	}

	public IShowUiSynthetic UiTypeAsIShowUiSynthetic()
	{
		return this.UiType<IShowUiSynthetic>().Value;
	}

	public static Offset<IShowUiCondition> CreateIShowUiCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TShowUi UiType_type = TShowUi.NONE, int UiTypeOffset = 0, bool KeepUiOpen = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddUiType(builder, UiTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddKeepUiOpen(builder, KeepUiOpen);
		AddUiTypeType(builder, UiType_type);
		AddType(builder, Type);
		return EndIShowUiCondition(builder);
	}

	public static void StartIShowUiCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddUiTypeType(FlatBufferBuilder builder, TShowUi uiTypeType)
	{
		builder.AddByte(2, (byte)uiTypeType, (byte)0);
	}

	public static void AddUiType(FlatBufferBuilder builder, int uiTypeOffset)
	{
		builder.AddOffset(3, uiTypeOffset, 0);
	}

	public static void AddKeepUiOpen(FlatBufferBuilder builder, bool keepUiOpen)
	{
		builder.AddBool(4, keepUiOpen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IShowUiCondition> EndIShowUiCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowUiCondition>(builder.EndTable());
	}

	public IShowUiConditionT UnPack()
	{
		IShowUiConditionT showUiConditionT = new IShowUiConditionT();
		UnPackTo(showUiConditionT);
		return showUiConditionT;
	}

	public void UnPackTo(IShowUiConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.UiType = new TShowUiUnion();
		_o.UiType.Type = UiTypeType;
		switch (UiTypeType)
		{
		case TShowUi.ICiacconaAvgBoard:
			_o.UiType.Value = (this.UiType<ICiacconaAvgBoard>().HasValue ? this.UiType<ICiacconaAvgBoard>().Value.UnPack() : null);
			break;
		case TShowUi.IInformationView:
			_o.UiType.Value = (this.UiType<IInformationView>().HasValue ? this.UiType<IInformationView>().Value.UnPack() : null);
			break;
		case TShowUi.IItemObtain:
			_o.UiType.Value = (this.UiType<IItemObtain>().HasValue ? this.UiType<IItemObtain>().Value.UnPack() : null);
			break;
		case TShowUi.IMowBuffDistribute:
			_o.UiType.Value = (this.UiType<IMowBuffDistribute>().HasValue ? this.UiType<IMowBuffDistribute>().Value.UnPack() : null);
			break;
		case TShowUi.IPermanentRogueUi:
			_o.UiType.Value = (this.UiType<IPermanentRogueUi>().HasValue ? this.UiType<IPermanentRogueUi>().Value.UnPack() : null);
			break;
		case TShowUi.IRogueAbilitySelect:
			_o.UiType.Value = (this.UiType<IRogueAbilitySelect>().HasValue ? this.UiType<IRogueAbilitySelect>().Value.UnPack() : null);
			break;
		case TShowUi.IRogueRandomEvent:
			_o.UiType.Value = (this.UiType<IRogueRandomEvent>().HasValue ? this.UiType<IRogueRandomEvent>().Value.UnPack() : null);
			break;
		case TShowUi.IRoleSkinTrialActivities:
			_o.UiType.Value = (this.UiType<IRoleSkinTrialActivities>().HasValue ? this.UiType<IRoleSkinTrialActivities>().Value.UnPack() : null);
			break;
		case TShowUi.IRoleTrialActivities:
			_o.UiType.Value = (this.UiType<IRoleTrialActivities>().HasValue ? this.UiType<IRoleTrialActivities>().Value.UnPack() : null);
			break;
		case TShowUi.IShowUiAll:
			_o.UiType.Value = (this.UiType<IShowUiAll>().HasValue ? this.UiType<IShowUiAll>().Value.UnPack() : null);
			break;
		case TShowUi.IShowUiCook:
			_o.UiType.Value = (this.UiType<IShowUiCook>().HasValue ? this.UiType<IShowUiCook>().Value.UnPack() : null);
			break;
		case TShowUi.IShowUiForging:
			_o.UiType.Value = (this.UiType<IShowUiForging>().HasValue ? this.UiType<IShowUiForging>().Value.UnPack() : null);
			break;
		case TShowUi.IShowUiSynthetic:
			_o.UiType.Value = (this.UiType<IShowUiSynthetic>().HasValue ? this.UiType<IShowUiSynthetic>().Value.UnPack() : null);
			break;
		}
		_o.KeepUiOpen = KeepUiOpen;
		_o.NullMask = NullMask;
	}

	public static Offset<IShowUiCondition> Pack(FlatBufferBuilder builder, IShowUiConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TShowUi uiType_type = ((_o.UiType != null) ? _o.UiType.Type : TShowUi.NONE);
		int uiTypeOffset = ((_o.UiType != null) ? TShowUiUnion.Pack(builder, _o.UiType) : 0);
		return CreateIShowUiCondition(builder, _o.Type, preConditionsOffset, uiType_type, uiTypeOffset, _o.KeepUiOpen, _o.NullMask);
	}
}
