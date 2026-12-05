using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRogueAbilitySelect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERogueAbilityType AbilityType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERogueAbilityType.None;
			}
			return (ERogueAbilityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BindId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRogueAbilitySelect GetRootAsIRogueAbilitySelect(ByteBuffer _bb)
	{
		return GetRootAsIRogueAbilitySelect(_bb, default);
	}

	public static IRogueAbilitySelect GetRootAsIRogueAbilitySelect(ByteBuffer _bb, IRogueAbilitySelect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueAbilitySelect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRogueAbilitySelect> CreateIRogueAbilitySelect(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All, ERogueAbilityType AbilityType = ERogueAbilityType.None, int BindId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBindId(builder, BindId);
		AddAbilityType(builder, AbilityType);
		AddType(builder, Type);
		return EndIRogueAbilitySelect(builder);
	}

	public static void StartIRogueAbilitySelect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAbilityType(FlatBufferBuilder builder, ERogueAbilityType abilityType)
	{
		builder.AddByte(1, (byte)abilityType, (byte)0);
	}

	public static void AddBindId(FlatBufferBuilder builder, int bindId)
	{
		builder.AddInt(2, bindId, 0);
	}

	public static Offset<IRogueAbilitySelect> EndIRogueAbilitySelect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueAbilitySelect>(builder.EndTable());
	}

	public IRogueAbilitySelectT UnPack()
	{
		IRogueAbilitySelectT rogueAbilitySelectT = new IRogueAbilitySelectT();
		UnPackTo(rogueAbilitySelectT);
		return rogueAbilitySelectT;
	}

	public void UnPackTo(IRogueAbilitySelectT _o)
	{
		_o.Type = Type;
		_o.AbilityType = AbilityType;
		_o.BindId = BindId;
	}

	public static Offset<IRogueAbilitySelect> Pack(FlatBufferBuilder builder, IRogueAbilitySelectT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRogueAbilitySelect(builder, _o.Type, _o.AbilityType, _o.BindId);
	}
}
