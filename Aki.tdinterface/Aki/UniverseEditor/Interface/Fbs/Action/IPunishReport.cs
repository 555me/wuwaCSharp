using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPunishReport : IFlatbufferObject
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

	public string SubText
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

	public EPunishReportShowType ShowType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EPunishReportShowType.Default;
			}
			return (EPunishReportShowType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPunishReport GetRootAsIPunishReport(ByteBuffer _bb)
	{
		return GetRootAsIPunishReport(_bb, default);
	}

	public static IPunishReport GetRootAsIPunishReport(ByteBuffer _bb, IPunishReport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPunishReport __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetSubTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSubTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IPunishReport> CreateIPunishReport(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, StringOffset MainTextOffset = default(StringOffset), StringOffset SubTextOffset = default(StringOffset), EPunishReportShowType ShowType = EPunishReportShowType.Default, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSubText(builder, SubTextOffset);
		AddMainText(builder, MainTextOffset);
		AddNullMask(builder, NullMask);
		AddShowType(builder, ShowType);
		AddType(builder, Type);
		return EndIPunishReport(builder);
	}

	public static void StartIPunishReport(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static void AddSubText(FlatBufferBuilder builder, StringOffset subTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, subTextOffset.Value, 0);
	}

	public static void AddShowType(FlatBufferBuilder builder, EPunishReportShowType showType)
	{
		builder.AddByte(3, (byte)showType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPunishReport> EndIPunishReport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPunishReport>(builder.EndTable());
	}

	public IPunishReportT UnPack()
	{
		IPunishReportT punishReportT = new IPunishReportT();
		UnPackTo(punishReportT);
		return punishReportT;
	}

	public void UnPackTo(IPunishReportT _o)
	{
		_o.Type = Type;
		_o.MainText = MainText;
		_o.SubText = SubText;
		_o.ShowType = ShowType;
		_o.NullMask = NullMask;
	}

	public static Offset<IPunishReport> Pack(FlatBufferBuilder builder, IPunishReportT _o)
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset mainTextOffset = ((_o.MainText == null) ? default(StringOffset) : builder.CreateString(_o.MainText));
		StringOffset subTextOffset = ((_o.SubText == null) ? default(StringOffset) : builder.CreateString(_o.SubText));
		return CreateIPunishReport(builder, _o.Type, mainTextOffset, subTextOffset, _o.ShowType, _o.NullMask);
	}
}
