using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRoverRogueAbilitySelectCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERoverRogueAbilitySelectType SelectType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERoverRogueAbilitySelectType.Shop;
			}
			return (ERoverRogueAbilitySelectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsReceived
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckRoverRogueAbilitySelectCondition GetRootAsICheckRoverRogueAbilitySelectCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckRoverRogueAbilitySelectCondition(_bb, default);
	}

	public static ICheckRoverRogueAbilitySelectCondition GetRootAsICheckRoverRogueAbilitySelectCondition(ByteBuffer _bb, ICheckRoverRogueAbilitySelectCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRoverRogueAbilitySelectCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckRoverRogueAbilitySelectCondition> CreateICheckRoverRogueAbilitySelectCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ERoverRogueAbilitySelectType SelectType = ERoverRogueAbilitySelectType.Shop, bool IsReceived = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddIsReceived(builder, IsReceived);
		AddSelectType(builder, SelectType);
		AddType(builder, Type);
		return EndICheckRoverRogueAbilitySelectCondition(builder);
	}

	public static void StartICheckRoverRogueAbilitySelectCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSelectType(FlatBufferBuilder builder, ERoverRogueAbilitySelectType selectType)
	{
		builder.AddByte(1, (byte)selectType, (byte)0);
	}

	public static void AddIsReceived(FlatBufferBuilder builder, bool isReceived)
	{
		builder.AddBool(2, isReceived, false);
	}

	public static Offset<ICheckRoverRogueAbilitySelectCondition> EndICheckRoverRogueAbilitySelectCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRoverRogueAbilitySelectCondition>(builder.EndTable());
	}

	public ICheckRoverRogueAbilitySelectConditionT UnPack()
	{
		ICheckRoverRogueAbilitySelectConditionT checkRoverRogueAbilitySelectConditionT = new ICheckRoverRogueAbilitySelectConditionT();
		UnPackTo(checkRoverRogueAbilitySelectConditionT);
		return checkRoverRogueAbilitySelectConditionT;
	}

	public void UnPackTo(ICheckRoverRogueAbilitySelectConditionT _o)
	{
		_o.Type = Type;
		_o.SelectType = SelectType;
		_o.IsReceived = IsReceived;
	}

	public static Offset<ICheckRoverRogueAbilitySelectCondition> Pack(FlatBufferBuilder builder, ICheckRoverRogueAbilitySelectConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckRoverRogueAbilitySelectCondition(builder, _o.Type, _o.SelectType, _o.IsReceived);
	}
}
