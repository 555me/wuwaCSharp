using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBadBuKingChallengeTip : IFlatbufferObject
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

	public string WarningText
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBadBuKingChallengeTip GetRootAsIBadBuKingChallengeTip(ByteBuffer _bb)
	{
		return GetRootAsIBadBuKingChallengeTip(_bb, default);
	}

	public static IBadBuKingChallengeTip GetRootAsIBadBuKingChallengeTip(ByteBuffer _bb, IBadBuKingChallengeTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBadBuKingChallengeTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWarningTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetWarningTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IBadBuKingChallengeTip> CreateIBadBuKingChallengeTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset WarningTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWarningText(builder, WarningTextOffset);
		AddType(builder, Type);
		return EndIBadBuKingChallengeTip(builder);
	}

	public static void StartIBadBuKingChallengeTip(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWarningText(FlatBufferBuilder builder, StringOffset warningTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, warningTextOffset.Value, 0);
	}

	public static Offset<IBadBuKingChallengeTip> EndIBadBuKingChallengeTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBadBuKingChallengeTip>(builder.EndTable());
	}

	public IBadBuKingChallengeTipT UnPack()
	{
		IBadBuKingChallengeTipT badBuKingChallengeTipT = new IBadBuKingChallengeTipT();
		UnPackTo(badBuKingChallengeTipT);
		return badBuKingChallengeTipT;
	}

	public void UnPackTo(IBadBuKingChallengeTipT _o)
	{
		_o.Type = Type;
		_o.WarningText = WarningText;
	}

	public static Offset<IBadBuKingChallengeTip> Pack(FlatBufferBuilder builder, IBadBuKingChallengeTipT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset warningTextOffset = ((_o.WarningText == null) ? default(StringOffset) : builder.CreateString(_o.WarningText));
		return CreateIBadBuKingChallengeTip(builder, _o.Type, warningTextOffset);
	}
}
