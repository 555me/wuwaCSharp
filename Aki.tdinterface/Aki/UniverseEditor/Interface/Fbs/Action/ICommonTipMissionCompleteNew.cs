using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTipMissionCompleteNew : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EQuestCommonTipType QuestType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EQuestCommonTipType.Branch;
			}
			return (EQuestCommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TipTextKey
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonTipMissionCompleteNew GetRootAsICommonTipMissionCompleteNew(ByteBuffer _bb)
	{
		return GetRootAsICommonTipMissionCompleteNew(_bb, default);
	}

	public static ICommonTipMissionCompleteNew GetRootAsICommonTipMissionCompleteNew(ByteBuffer _bb, ICommonTipMissionCompleteNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTipMissionCompleteNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTipTextKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTipTextKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ICommonTipMissionCompleteNew> CreateICommonTipMissionCompleteNew(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, EQuestCommonTipType QuestType = EQuestCommonTipType.Branch, StringOffset TipTextKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTipTextKey(builder, TipTextKeyOffset);
		AddQuestType(builder, QuestType);
		AddType(builder, Type);
		return EndICommonTipMissionCompleteNew(builder);
	}

	public static void StartICommonTipMissionCompleteNew(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestType(FlatBufferBuilder builder, EQuestCommonTipType questType)
	{
		builder.AddByte(1, (byte)questType, (byte)0);
	}

	public static void AddTipTextKey(FlatBufferBuilder builder, StringOffset tipTextKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tipTextKeyOffset.Value, 0);
	}

	public static Offset<ICommonTipMissionCompleteNew> EndICommonTipMissionCompleteNew(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTipMissionCompleteNew>(builder.EndTable());
	}

	public ICommonTipMissionCompleteNewT UnPack()
	{
		ICommonTipMissionCompleteNewT commonTipMissionCompleteNewT = new ICommonTipMissionCompleteNewT();
		UnPackTo(commonTipMissionCompleteNewT);
		return commonTipMissionCompleteNewT;
	}

	public void UnPackTo(ICommonTipMissionCompleteNewT _o)
	{
		_o.Type = Type;
		_o.QuestType = QuestType;
		_o.TipTextKey = TipTextKey;
	}

	public static Offset<ICommonTipMissionCompleteNew> Pack(FlatBufferBuilder builder, ICommonTipMissionCompleteNewT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tipTextKeyOffset = ((_o.TipTextKey == null) ? default(StringOffset) : builder.CreateString(_o.TipTextKey));
		return CreateICommonTipMissionCompleteNew(builder, _o.Type, _o.QuestType, tipTextKeyOffset);
	}
}
