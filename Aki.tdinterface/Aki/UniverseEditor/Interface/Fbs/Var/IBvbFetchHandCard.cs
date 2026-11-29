using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbFetchHandCard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IBvbCardFilterGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBvbCardFilterGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbFetchHandCard GetRootAsIBvbFetchHandCard(ByteBuffer _bb)
	{
		return GetRootAsIBvbFetchHandCard(_bb, default);
	}

	public static IBvbFetchHandCard GetRootAsIBvbFetchHandCard(ByteBuffer _bb, IBvbFetchHandCard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbFetchHandCard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbFetchHandCard> CreateIBvbFetchHandCard(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar, Offset<IBvbCardFilterGroup> ConditionOffset = default(Offset<IBvbCardFilterGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCondition(builder, ConditionOffset);
		AddType(builder, Type);
		return EndIBvbFetchHandCard(builder);
	}

	public static void StartIBvbFetchHandCard(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IBvbCardFilterGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static Offset<IBvbFetchHandCard> EndIBvbFetchHandCard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbFetchHandCard>(builder.EndTable());
	}

	public IBvbFetchHandCardT UnPack()
	{
		IBvbFetchHandCardT bvbFetchHandCardT = new IBvbFetchHandCardT();
		UnPackTo(bvbFetchHandCardT);
		return bvbFetchHandCardT;
	}

	public void UnPackTo(IBvbFetchHandCardT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
	}

	public static Offset<IBvbFetchHandCard> Pack(FlatBufferBuilder builder, IBvbFetchHandCardT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBvbCardFilterGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IBvbCardFilterGroup>) : IBvbCardFilterGroup.Pack(builder, _o.Condition));
		return CreateIBvbFetchHandCard(builder, _o.Type, conditionOffset);
	}
}
