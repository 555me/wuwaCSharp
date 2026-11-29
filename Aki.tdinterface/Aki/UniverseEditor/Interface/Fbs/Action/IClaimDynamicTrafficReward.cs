using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClaimDynamicTrafficReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicEntityRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicEntityRewardType.Traffic;
			}
			return (EDynamicEntityRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClaimDynamicTrafficReward GetRootAsIClaimDynamicTrafficReward(ByteBuffer _bb)
	{
		return GetRootAsIClaimDynamicTrafficReward(_bb, default);
	}

	public static IClaimDynamicTrafficReward GetRootAsIClaimDynamicTrafficReward(ByteBuffer _bb, IClaimDynamicTrafficReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClaimDynamicTrafficReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClaimDynamicTrafficReward> CreateIClaimDynamicTrafficReward(FlatBufferBuilder builder, EDynamicEntityRewardType Type = EDynamicEntityRewardType.Traffic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClaimDynamicTrafficReward(builder);
	}

	public static void StartIClaimDynamicTrafficReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicEntityRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClaimDynamicTrafficReward> EndIClaimDynamicTrafficReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClaimDynamicTrafficReward>(builder.EndTable());
	}

	public IClaimDynamicTrafficRewardT UnPack()
	{
		IClaimDynamicTrafficRewardT claimDynamicTrafficRewardT = new IClaimDynamicTrafficRewardT();
		UnPackTo(claimDynamicTrafficRewardT);
		return claimDynamicTrafficRewardT;
	}

	public void UnPackTo(IClaimDynamicTrafficRewardT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClaimDynamicTrafficReward> Pack(FlatBufferBuilder builder, IClaimDynamicTrafficRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClaimDynamicTrafficReward(builder, _o.Type);
	}
}
