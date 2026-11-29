using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDaemonHackPresetCode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Code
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

	public bool IsCorrect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Order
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

	public static IDaemonHackPresetCode GetRootAsIDaemonHackPresetCode(ByteBuffer _bb)
	{
		return GetRootAsIDaemonHackPresetCode(_bb, default);
	}

	public static IDaemonHackPresetCode GetRootAsIDaemonHackPresetCode(ByteBuffer _bb, IDaemonHackPresetCode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDaemonHackPresetCode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCodeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCodeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IDaemonHackPresetCode> CreateIDaemonHackPresetCode(FlatBufferBuilder builder, StringOffset CodeOffset = default(StringOffset), bool IsCorrect = false, int Order = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOrder(builder, Order);
		AddCode(builder, CodeOffset);
		AddNullMask(builder, NullMask);
		AddIsCorrect(builder, IsCorrect);
		return EndIDaemonHackPresetCode(builder);
	}

	public static void StartIDaemonHackPresetCode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCode(FlatBufferBuilder builder, StringOffset codeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, codeOffset.Value, 0);
	}

	public static void AddIsCorrect(FlatBufferBuilder builder, bool isCorrect)
	{
		builder.AddBool(1, isCorrect, false);
	}

	public static void AddOrder(FlatBufferBuilder builder, int order)
	{
		builder.AddInt(2, order, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDaemonHackPresetCode> EndIDaemonHackPresetCode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDaemonHackPresetCode>(builder.EndTable());
	}

	public IDaemonHackPresetCodeT UnPack()
	{
		IDaemonHackPresetCodeT daemonHackPresetCodeT = new IDaemonHackPresetCodeT();
		UnPackTo(daemonHackPresetCodeT);
		return daemonHackPresetCodeT;
	}

	public void UnPackTo(IDaemonHackPresetCodeT _o)
	{
		_o.Code = Code;
		_o.IsCorrect = IsCorrect;
		_o.Order = Order;
		_o.NullMask = NullMask;
	}

	public static Offset<IDaemonHackPresetCode> Pack(FlatBufferBuilder builder, IDaemonHackPresetCodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset codeOffset = ((_o.Code == null) ? default(StringOffset) : builder.CreateString(_o.Code));
		return CreateIDaemonHackPresetCode(builder, codeOffset, _o.IsCorrect, _o.Order, _o.NullMask);
	}
}
