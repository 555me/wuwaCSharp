using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideRaiseHpPotionLimit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RaiseValue
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IDarkTideRaiseHpPotionLimit GetRootAsIDarkTideRaiseHpPotionLimit(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideRaiseHpPotionLimit(_bb, default);
	}

	public static IDarkTideRaiseHpPotionLimit GetRootAsIDarkTideRaiseHpPotionLimit(ByteBuffer _bb, IDarkTideRaiseHpPotionLimit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideRaiseHpPotionLimit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideRaiseHpPotionLimit> CreateIDarkTideRaiseHpPotionLimit(FlatBufferBuilder builder, int RaiseValue = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRaiseValue(builder, RaiseValue);
		return EndIDarkTideRaiseHpPotionLimit(builder);
	}

	public static void StartIDarkTideRaiseHpPotionLimit(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRaiseValue(FlatBufferBuilder builder, int raiseValue)
	{
		builder.AddInt(0, raiseValue, 0);
	}

	public static Offset<IDarkTideRaiseHpPotionLimit> EndIDarkTideRaiseHpPotionLimit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideRaiseHpPotionLimit>(builder.EndTable());
	}

	public IDarkTideRaiseHpPotionLimitT UnPack()
	{
		IDarkTideRaiseHpPotionLimitT darkTideRaiseHpPotionLimitT = new IDarkTideRaiseHpPotionLimitT();
		UnPackTo(darkTideRaiseHpPotionLimitT);
		return darkTideRaiseHpPotionLimitT;
	}

	public void UnPackTo(IDarkTideRaiseHpPotionLimitT _o)
	{
		_o.RaiseValue = RaiseValue;
	}

	public static Offset<IDarkTideRaiseHpPotionLimit> Pack(FlatBufferBuilder builder, IDarkTideRaiseHpPotionLimitT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideRaiseHpPotionLimit(builder, _o.RaiseValue);
	}
}
