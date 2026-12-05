using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideApplyRewardEffectRefreshDyingCount : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideApplyRewardEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideApplyRewardEffectType.RefreshDyingCount;
			}
			return (EDarkTideApplyRewardEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideApplyRewardEffectRefreshDyingCount GetRootAsIDarkTideApplyRewardEffectRefreshDyingCount(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideApplyRewardEffectRefreshDyingCount(_bb, default);
	}

	public static IDarkTideApplyRewardEffectRefreshDyingCount GetRootAsIDarkTideApplyRewardEffectRefreshDyingCount(ByteBuffer _bb, IDarkTideApplyRewardEffectRefreshDyingCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideApplyRewardEffectRefreshDyingCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideApplyRewardEffectRefreshDyingCount> CreateIDarkTideApplyRewardEffectRefreshDyingCount(FlatBufferBuilder builder, EDarkTideApplyRewardEffectType Type = EDarkTideApplyRewardEffectType.RefreshDyingCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideApplyRewardEffectRefreshDyingCount(builder);
	}

	public static void StartIDarkTideApplyRewardEffectRefreshDyingCount(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideApplyRewardEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideApplyRewardEffectRefreshDyingCount> EndIDarkTideApplyRewardEffectRefreshDyingCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideApplyRewardEffectRefreshDyingCount>(builder.EndTable());
	}

	public IDarkTideApplyRewardEffectRefreshDyingCountT UnPack()
	{
		IDarkTideApplyRewardEffectRefreshDyingCountT darkTideApplyRewardEffectRefreshDyingCountT = new IDarkTideApplyRewardEffectRefreshDyingCountT();
		UnPackTo(darkTideApplyRewardEffectRefreshDyingCountT);
		return darkTideApplyRewardEffectRefreshDyingCountT;
	}

	public void UnPackTo(IDarkTideApplyRewardEffectRefreshDyingCountT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideApplyRewardEffectRefreshDyingCount> Pack(FlatBufferBuilder builder, IDarkTideApplyRewardEffectRefreshDyingCountT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideApplyRewardEffectRefreshDyingCount(builder, _o.Type);
	}
}
