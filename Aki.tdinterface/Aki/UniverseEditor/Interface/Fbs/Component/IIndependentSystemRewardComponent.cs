using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIndependentSystemRewardComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IDarkTideIndependentSystemReward? RewardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideIndependentSystemReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIndependentSystemRewardComponent GetRootAsIIndependentSystemRewardComponent(ByteBuffer _bb)
	{
		return GetRootAsIIndependentSystemRewardComponent(_bb, default);
	}

	public static IIndependentSystemRewardComponent GetRootAsIIndependentSystemRewardComponent(ByteBuffer _bb, IIndependentSystemRewardComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIndependentSystemRewardComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IIndependentSystemRewardComponent> CreateIIndependentSystemRewardComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IDarkTideIndependentSystemReward> RewardTypeOffset = default(Offset<IDarkTideIndependentSystemReward>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRewardType(builder, RewardTypeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIIndependentSystemRewardComponent(builder);
	}

	public static void StartIIndependentSystemRewardComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRewardType(FlatBufferBuilder builder, Offset<IDarkTideIndependentSystemReward> rewardTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rewardTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IIndependentSystemRewardComponent> EndIIndependentSystemRewardComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIndependentSystemRewardComponent>(builder.EndTable());
	}

	public IIndependentSystemRewardComponentT UnPack()
	{
		IIndependentSystemRewardComponentT independentSystemRewardComponentT = new IIndependentSystemRewardComponentT();
		UnPackTo(independentSystemRewardComponentT);
		return independentSystemRewardComponentT;
	}

	public void UnPackTo(IIndependentSystemRewardComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RewardType = (RewardType.HasValue ? RewardType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IIndependentSystemRewardComponent> Pack(FlatBufferBuilder builder, IIndependentSystemRewardComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDarkTideIndependentSystemReward> rewardTypeOffset = ((_o.RewardType == null) ? default(Offset<IDarkTideIndependentSystemReward>) : IDarkTideIndependentSystemReward.Pack(builder, _o.RewardType));
		return CreateIIndependentSystemRewardComponent(builder, _o.Disabled, rewardTypeOffset, _o.NullMask);
	}
}
