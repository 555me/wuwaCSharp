using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestFailedConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOnlineParticipateRule OnlineParticipateRule
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOnlineParticipateRule.AnyPlayer;
			}
			return (EOnlineParticipateRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IQuestFailedConfig GetRootAsIQuestFailedConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestFailedConfig(_bb, default);
	}

	public static IQuestFailedConfig GetRootAsIQuestFailedConfig(ByteBuffer _bb, IQuestFailedConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestFailedConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestFailedConfig> CreateIQuestFailedConfig(FlatBufferBuilder builder, EOnlineParticipateRule OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddOnlineParticipateRule(builder, OnlineParticipateRule);
		return EndIQuestFailedConfig(builder);
	}

	public static void StartIQuestFailedConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOnlineParticipateRule(FlatBufferBuilder builder, EOnlineParticipateRule onlineParticipateRule)
	{
		builder.AddByte(0, (byte)onlineParticipateRule, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IQuestFailedConfig> EndIQuestFailedConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestFailedConfig>(builder.EndTable());
	}

	public IQuestFailedConfigT UnPack()
	{
		IQuestFailedConfigT questFailedConfigT = new IQuestFailedConfigT();
		UnPackTo(questFailedConfigT);
		return questFailedConfigT;
	}

	public void UnPackTo(IQuestFailedConfigT _o)
	{
		_o.OnlineParticipateRule = OnlineParticipateRule;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestFailedConfig> Pack(FlatBufferBuilder builder, IQuestFailedConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestFailedConfig(builder, _o.OnlineParticipateRule, _o.NullMask);
	}
}
