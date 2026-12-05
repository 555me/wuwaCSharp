using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOptionLockTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidAppendText
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidHintText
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

	public int AppendTextId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HintTextId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IOptionLockTip GetRootAsIOptionLockTip(ByteBuffer _bb)
	{
		return GetRootAsIOptionLockTip(_bb, default);
	}

	public static IOptionLockTip GetRootAsIOptionLockTip(ByteBuffer _bb, IOptionLockTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOptionLockTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidAppendTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidAppendTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetTidHintTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidHintTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IOptionLockTip> CreateIOptionLockTip(FlatBufferBuilder builder, StringOffset TidAppendTextOffset = default(StringOffset), StringOffset TidHintTextOffset = default(StringOffset), int AppendTextId = 0, int HintTextId = 0, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHintTextId(builder, HintTextId);
		AddAppendTextId(builder, AppendTextId);
		AddTidHintText(builder, TidHintTextOffset);
		AddTidAppendText(builder, TidAppendTextOffset);
		AddNullMask(builder, NullMask);
		return EndIOptionLockTip(builder);
	}

	public static void StartIOptionLockTip(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTidAppendText(FlatBufferBuilder builder, StringOffset tidAppendTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidAppendTextOffset.Value, 0);
	}

	public static void AddTidHintText(FlatBufferBuilder builder, StringOffset tidHintTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidHintTextOffset.Value, 0);
	}

	public static void AddAppendTextId(FlatBufferBuilder builder, int appendTextId)
	{
		builder.AddInt(2, appendTextId, 0);
	}

	public static void AddHintTextId(FlatBufferBuilder builder, int hintTextId)
	{
		builder.AddInt(3, hintTextId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IOptionLockTip> EndIOptionLockTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOptionLockTip>(builder.EndTable());
	}

	public IOptionLockTipT UnPack()
	{
		IOptionLockTipT optionLockTipT = new IOptionLockTipT();
		UnPackTo(optionLockTipT);
		return optionLockTipT;
	}

	public void UnPackTo(IOptionLockTipT _o)
	{
		_o.TidAppendText = TidAppendText;
		_o.TidHintText = TidHintText;
		_o.AppendTextId = AppendTextId;
		_o.HintTextId = HintTextId;
		_o.NullMask = NullMask;
	}

	public static Offset<IOptionLockTip> Pack(FlatBufferBuilder builder, IOptionLockTipT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidAppendTextOffset = ((_o.TidAppendText == null) ? default(StringOffset) : builder.CreateString(_o.TidAppendText));
		StringOffset tidHintTextOffset = ((_o.TidHintText == null) ? default(StringOffset) : builder.CreateString(_o.TidHintText));
		return CreateIOptionLockTip(builder, tidAppendTextOffset, tidHintTextOffset, _o.AppendTextId, _o.HintTextId, _o.NullMask);
	}
}
