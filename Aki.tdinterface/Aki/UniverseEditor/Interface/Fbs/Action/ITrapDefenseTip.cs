using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefenseTip : IFlatbufferObject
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

	public string MainText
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

	public ETrapDefenseTipType TipType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETrapDefenseTipType.OpenNewAreaTip;
			}
			return (ETrapDefenseTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseTip GetRootAsITrapDefenseTip(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseTip(_bb, default);
	}

	public static ITrapDefenseTip GetRootAsITrapDefenseTip(ByteBuffer _bb, ITrapDefenseTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMainTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMainTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITrapDefenseTip> CreateITrapDefenseTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset MainTextOffset = default(StringOffset), ETrapDefenseTipType TipType = ETrapDefenseTipType.OpenNewAreaTip)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMainText(builder, MainTextOffset);
		AddTipType(builder, TipType);
		AddType(builder, Type);
		return EndITrapDefenseTip(builder);
	}

	public static void StartITrapDefenseTip(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMainText(FlatBufferBuilder builder, StringOffset mainTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mainTextOffset.Value, 0);
	}

	public static void AddTipType(FlatBufferBuilder builder, ETrapDefenseTipType tipType)
	{
		builder.AddByte(2, (byte)tipType, (byte)0);
	}

	public static Offset<ITrapDefenseTip> EndITrapDefenseTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseTip>(builder.EndTable());
	}

	public ITrapDefenseTipT UnPack()
	{
		ITrapDefenseTipT trapDefenseTipT = new ITrapDefenseTipT();
		UnPackTo(trapDefenseTipT);
		return trapDefenseTipT;
	}

	public void UnPackTo(ITrapDefenseTipT _o)
	{
		_o.Type = Type;
		_o.MainText = MainText;
		_o.TipType = TipType;
	}

	public static Offset<ITrapDefenseTip> Pack(FlatBufferBuilder builder, ITrapDefenseTipT _o)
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
		StringOffset mainTextOffset = ((_o.MainText == null) ? default(StringOffset) : builder.CreateString(_o.MainText));
		return CreateITrapDefenseTip(builder, _o.Type, mainTextOffset, _o.TipType);
	}
}
