using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IShowcaseDeliveryReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AchievedDollCount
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

	public int DropId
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

	public static IShowcaseDeliveryReward GetRootAsIShowcaseDeliveryReward(ByteBuffer _bb)
	{
		return GetRootAsIShowcaseDeliveryReward(_bb, default);
	}

	public static IShowcaseDeliveryReward GetRootAsIShowcaseDeliveryReward(ByteBuffer _bb, IShowcaseDeliveryReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowcaseDeliveryReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowcaseDeliveryReward> CreateIShowcaseDeliveryReward(FlatBufferBuilder builder, int AchievedDollCount = 0, int DropId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDropId(builder, DropId);
		AddAchievedDollCount(builder, AchievedDollCount);
		return EndIShowcaseDeliveryReward(builder);
	}

	public static void StartIShowcaseDeliveryReward(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddAchievedDollCount(FlatBufferBuilder builder, int achievedDollCount)
	{
		builder.AddInt(0, achievedDollCount, 0);
	}

	public static void AddDropId(FlatBufferBuilder builder, int dropId)
	{
		builder.AddInt(1, dropId, 0);
	}

	public static Offset<IShowcaseDeliveryReward> EndIShowcaseDeliveryReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowcaseDeliveryReward>(builder.EndTable());
	}

	public IShowcaseDeliveryRewardT UnPack()
	{
		IShowcaseDeliveryRewardT showcaseDeliveryRewardT = new IShowcaseDeliveryRewardT();
		UnPackTo(showcaseDeliveryRewardT);
		return showcaseDeliveryRewardT;
	}

	public void UnPackTo(IShowcaseDeliveryRewardT _o)
	{
		_o.AchievedDollCount = AchievedDollCount;
		_o.DropId = DropId;
	}

	public static Offset<IShowcaseDeliveryReward> Pack(FlatBufferBuilder builder, IShowcaseDeliveryRewardT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowcaseDeliveryReward(builder, _o.AchievedDollCount, _o.DropId);
	}
}
