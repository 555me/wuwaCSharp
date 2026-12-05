using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IBattleCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBattleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBattleConditionType.BattleTag;
			}
			return (EBattleConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBattleCondition GetRootAsIBattleCondition(ByteBuffer _bb)
	{
		return GetRootAsIBattleCondition(_bb, default);
	}

	public static IBattleCondition GetRootAsIBattleCondition(ByteBuffer _bb, IBattleCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBattleCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBattleCondition> CreateIBattleCondition(FlatBufferBuilder builder, EBattleConditionType Type = EBattleConditionType.BattleTag)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBattleCondition(builder);
	}

	public static void StartIBattleCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBattleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBattleCondition> EndIBattleCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBattleCondition>(builder.EndTable());
	}

	public IBattleConditionT UnPack()
	{
		IBattleConditionT battleConditionT = new IBattleConditionT();
		UnPackTo(battleConditionT);
		return battleConditionT;
	}

	public void UnPackTo(IBattleConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBattleCondition> Pack(FlatBufferBuilder builder, IBattleConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBattleCondition(builder, _o.Type);
	}
}
