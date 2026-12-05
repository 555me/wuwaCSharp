using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideApplyRewardEffectBase : IFlatbufferObject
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

	public static IDarkTideApplyRewardEffectBase GetRootAsIDarkTideApplyRewardEffectBase(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideApplyRewardEffectBase(_bb, default);
	}

	public static IDarkTideApplyRewardEffectBase GetRootAsIDarkTideApplyRewardEffectBase(ByteBuffer _bb, IDarkTideApplyRewardEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideApplyRewardEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideApplyRewardEffectBase> CreateIDarkTideApplyRewardEffectBase(FlatBufferBuilder builder, EDarkTideApplyRewardEffectType Type = EDarkTideApplyRewardEffectType.RefreshDyingCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideApplyRewardEffectBase(builder);
	}

	public static void StartIDarkTideApplyRewardEffectBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideApplyRewardEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideApplyRewardEffectBase> EndIDarkTideApplyRewardEffectBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideApplyRewardEffectBase>(builder.EndTable());
	}

	public IDarkTideApplyRewardEffectBaseT UnPack()
	{
		IDarkTideApplyRewardEffectBaseT darkTideApplyRewardEffectBaseT = new IDarkTideApplyRewardEffectBaseT();
		UnPackTo(darkTideApplyRewardEffectBaseT);
		return darkTideApplyRewardEffectBaseT;
	}

	public void UnPackTo(IDarkTideApplyRewardEffectBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideApplyRewardEffectBase> Pack(FlatBufferBuilder builder, IDarkTideApplyRewardEffectBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideApplyRewardEffectBase(builder, _o.Type);
	}
}
