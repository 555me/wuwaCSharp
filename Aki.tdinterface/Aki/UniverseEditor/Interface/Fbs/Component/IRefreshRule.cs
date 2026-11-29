using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshRule : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRefreshRule GetRootAsIRefreshRule(ByteBuffer _bb)
	{
		return GetRootAsIRefreshRule(_bb, default);
	}

	public static IRefreshRule GetRootAsIRefreshRule(ByteBuffer _bb, IRefreshRule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshRule __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRefreshRule> CreateIRefreshRule(FlatBufferBuilder builder, ERefreshRule Type = ERefreshRule.CD)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRefreshRule(builder);
	}

	public static void StartIRefreshRule(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERefreshRule type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRefreshRule> EndIRefreshRule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshRule>(builder.EndTable());
	}

	public IRefreshRuleT UnPack()
	{
		IRefreshRuleT refreshRuleT = new IRefreshRuleT();
		UnPackTo(refreshRuleT);
		return refreshRuleT;
	}

	public void UnPackTo(IRefreshRuleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRefreshRule> Pack(FlatBufferBuilder builder, IRefreshRuleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRefreshRule(builder, _o.Type);
	}
}
