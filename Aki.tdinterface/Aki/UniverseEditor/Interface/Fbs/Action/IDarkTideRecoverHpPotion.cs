using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideRecoverHpPotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDarkTideHpPotionRecoverRefillFull? RecoverConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideHpPotionRecoverRefillFull).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideRecoverHpPotion GetRootAsIDarkTideRecoverHpPotion(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideRecoverHpPotion(_bb, default);
	}

	public static IDarkTideRecoverHpPotion GetRootAsIDarkTideRecoverHpPotion(ByteBuffer _bb, IDarkTideRecoverHpPotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideRecoverHpPotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideRecoverHpPotion> CreateIDarkTideRecoverHpPotion(FlatBufferBuilder builder, Offset<IDarkTideHpPotionRecoverRefillFull> RecoverConfigOffset = default(Offset<IDarkTideHpPotionRecoverRefillFull>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRecoverConfig(builder, RecoverConfigOffset);
		return EndIDarkTideRecoverHpPotion(builder);
	}

	public static void StartIDarkTideRecoverHpPotion(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRecoverConfig(FlatBufferBuilder builder, Offset<IDarkTideHpPotionRecoverRefillFull> recoverConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, recoverConfigOffset.Value, 0);
	}

	public static Offset<IDarkTideRecoverHpPotion> EndIDarkTideRecoverHpPotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideRecoverHpPotion>(builder.EndTable());
	}

	public IDarkTideRecoverHpPotionT UnPack()
	{
		IDarkTideRecoverHpPotionT darkTideRecoverHpPotionT = new IDarkTideRecoverHpPotionT();
		UnPackTo(darkTideRecoverHpPotionT);
		return darkTideRecoverHpPotionT;
	}

	public void UnPackTo(IDarkTideRecoverHpPotionT _o)
	{
		_o.RecoverConfig = (RecoverConfig.HasValue ? RecoverConfig.Value.UnPack() : null);
	}

	public static Offset<IDarkTideRecoverHpPotion> Pack(FlatBufferBuilder builder, IDarkTideRecoverHpPotionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDarkTideHpPotionRecoverRefillFull> recoverConfigOffset = ((_o.RecoverConfig == null) ? default(Offset<IDarkTideHpPotionRecoverRefillFull>) : IDarkTideHpPotionRecoverRefillFull.Pack(builder, _o.RecoverConfig));
		return CreateIDarkTideRecoverHpPotion(builder, recoverConfigOffset);
	}
}
