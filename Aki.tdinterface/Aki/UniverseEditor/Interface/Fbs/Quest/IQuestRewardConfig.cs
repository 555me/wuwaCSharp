using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestRewardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RewardId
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

	public EItemGetUiType RewardGetUiType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EItemGetUiType.None;
			}
			return (EItemGetUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IItemGetUiConfigSpecialQuest).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IQuestRewardConfig GetRootAsIQuestRewardConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestRewardConfig(_bb, default);
	}

	public static IQuestRewardConfig GetRootAsIQuestRewardConfig(ByteBuffer _bb, IQuestRewardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestRewardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestRewardConfig> CreateIQuestRewardConfig(FlatBufferBuilder builder, int RewardId = 0, EItemGetUiType RewardGetUiType = EItemGetUiType.None, Offset<IItemGetUiConfigSpecialQuest> UiConfigOffset = default(Offset<IItemGetUiConfigSpecialQuest>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddUiConfig(builder, UiConfigOffset);
		AddRewardId(builder, RewardId);
		AddNullMask(builder, NullMask);
		AddRewardGetUiType(builder, RewardGetUiType);
		return EndIQuestRewardConfig(builder);
	}

	public static void StartIQuestRewardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(0, rewardId, 0);
	}

	public static void AddRewardGetUiType(FlatBufferBuilder builder, EItemGetUiType rewardGetUiType)
	{
		builder.AddByte(1, (byte)rewardGetUiType, (byte)0);
	}

	public static void AddUiConfig(FlatBufferBuilder builder, Offset<IItemGetUiConfigSpecialQuest> uiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, uiConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IQuestRewardConfig> EndIQuestRewardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestRewardConfig>(builder.EndTable());
	}

	public IQuestRewardConfigT UnPack()
	{
		IQuestRewardConfigT questRewardConfigT = new IQuestRewardConfigT();
		UnPackTo(questRewardConfigT);
		return questRewardConfigT;
	}

	public void UnPackTo(IQuestRewardConfigT _o)
	{
		_o.RewardId = RewardId;
		_o.RewardGetUiType = RewardGetUiType;
		_o.UiConfig = (UiConfig.HasValue ? UiConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestRewardConfig> Pack(FlatBufferBuilder builder, IQuestRewardConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IItemGetUiConfigSpecialQuest> uiConfigOffset = ((_o.UiConfig == null) ? default(Offset<IItemGetUiConfigSpecialQuest>) : IItemGetUiConfigSpecialQuest.Pack(builder, _o.UiConfig));
		return CreateIQuestRewardConfig(builder, _o.RewardId, _o.RewardGetUiType, uiConfigOffset, _o.NullMask);
	}
}
