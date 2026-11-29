using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTipChallengeCondition : IFlatbufferObject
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

	public string TidMainText
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidSubText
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

	public static ICommonTipChallengeCondition GetRootAsICommonTipChallengeCondition(ByteBuffer _bb)
	{
		return GetRootAsICommonTipChallengeCondition(_bb, default);
	}

	public static ICommonTipChallengeCondition GetRootAsICommonTipChallengeCondition(ByteBuffer _bb, ICommonTipChallengeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTipChallengeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMainTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidMainTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetTidSubTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidSubTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ICommonTipChallengeCondition> CreateICommonTipChallengeCondition(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset TidMainTextOffset = default(StringOffset), StringOffset TidSubTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTidSubText(builder, TidSubTextOffset);
		AddTidMainText(builder, TidMainTextOffset);
		AddType(builder, Type);
		return EndICommonTipChallengeCondition(builder);
	}

	public static void StartICommonTipChallengeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidMainText(FlatBufferBuilder builder, StringOffset tidMainTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidMainTextOffset.Value, 0);
	}

	public static void AddTidSubText(FlatBufferBuilder builder, StringOffset tidSubTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidSubTextOffset.Value, 0);
	}

	public static Offset<ICommonTipChallengeCondition> EndICommonTipChallengeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTipChallengeCondition>(builder.EndTable());
	}

	public ICommonTipChallengeConditionT UnPack()
	{
		ICommonTipChallengeConditionT commonTipChallengeConditionT = new ICommonTipChallengeConditionT();
		UnPackTo(commonTipChallengeConditionT);
		return commonTipChallengeConditionT;
	}

	public void UnPackTo(ICommonTipChallengeConditionT _o)
	{
		_o.Type = Type;
		_o.TidMainText = TidMainText;
		_o.TidSubText = TidSubText;
	}

	public static Offset<ICommonTipChallengeCondition> Pack(FlatBufferBuilder builder, ICommonTipChallengeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidMainTextOffset = ((_o.TidMainText == null) ? default(StringOffset) : builder.CreateString(_o.TidMainText));
		StringOffset tidSubTextOffset = ((_o.TidSubText == null) ? default(StringOffset) : builder.CreateString(_o.TidSubText));
		return CreateICommonTipChallengeCondition(builder, _o.Type, tidMainTextOffset, tidSubTextOffset);
	}
}
