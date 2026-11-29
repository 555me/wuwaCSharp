using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICdRefreshRule : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERefreshRule Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERefreshRule.CD;
			}
			return (ERefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Cd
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICdRefreshRule GetRootAsICdRefreshRule(ByteBuffer _bb)
	{
		return GetRootAsICdRefreshRule(_bb, default);
	}

	public static ICdRefreshRule GetRootAsICdRefreshRule(ByteBuffer _bb, ICdRefreshRule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICdRefreshRule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICdRefreshRule> CreateICdRefreshRule(FlatBufferBuilder builder, ERefreshRule Type = ERefreshRule.CD, int Cd = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCd(builder, Cd);
		AddType(builder, Type);
		return EndICdRefreshRule(builder);
	}

	public static void StartICdRefreshRule(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERefreshRule type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCd(FlatBufferBuilder builder, int cd)
	{
		builder.AddInt(1, cd, 0);
	}

	public static Offset<ICdRefreshRule> EndICdRefreshRule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICdRefreshRule>(builder.EndTable());
	}

	public ICdRefreshRuleT UnPack()
	{
		ICdRefreshRuleT cdRefreshRuleT = new ICdRefreshRuleT();
		UnPackTo(cdRefreshRuleT);
		return cdRefreshRuleT;
	}

	public void UnPackTo(ICdRefreshRuleT _o)
	{
		_o.Type = Type;
		_o.Cd = Cd;
	}

	public static Offset<ICdRefreshRule> Pack(FlatBufferBuilder builder, ICdRefreshRuleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICdRefreshRule(builder, _o.Type, _o.Cd);
	}
}
