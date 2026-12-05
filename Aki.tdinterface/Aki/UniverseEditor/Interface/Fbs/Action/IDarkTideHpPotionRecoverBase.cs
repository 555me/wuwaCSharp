using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideHpPotionRecoverBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideHpPotionRecoverType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideHpPotionRecoverType.RefillFull;
			}
			return (EDarkTideHpPotionRecoverType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideHpPotionRecoverBase GetRootAsIDarkTideHpPotionRecoverBase(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideHpPotionRecoverBase(_bb, default);
	}

	public static IDarkTideHpPotionRecoverBase GetRootAsIDarkTideHpPotionRecoverBase(ByteBuffer _bb, IDarkTideHpPotionRecoverBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideHpPotionRecoverBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideHpPotionRecoverBase> CreateIDarkTideHpPotionRecoverBase(FlatBufferBuilder builder, EDarkTideHpPotionRecoverType Type = EDarkTideHpPotionRecoverType.RefillFull)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDarkTideHpPotionRecoverBase(builder);
	}

	public static void StartIDarkTideHpPotionRecoverBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideHpPotionRecoverType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDarkTideHpPotionRecoverBase> EndIDarkTideHpPotionRecoverBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideHpPotionRecoverBase>(builder.EndTable());
	}

	public IDarkTideHpPotionRecoverBaseT UnPack()
	{
		IDarkTideHpPotionRecoverBaseT darkTideHpPotionRecoverBaseT = new IDarkTideHpPotionRecoverBaseT();
		UnPackTo(darkTideHpPotionRecoverBaseT);
		return darkTideHpPotionRecoverBaseT;
	}

	public void UnPackTo(IDarkTideHpPotionRecoverBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDarkTideHpPotionRecoverBase> Pack(FlatBufferBuilder builder, IDarkTideHpPotionRecoverBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideHpPotionRecoverBase(builder, _o.Type);
	}
}
