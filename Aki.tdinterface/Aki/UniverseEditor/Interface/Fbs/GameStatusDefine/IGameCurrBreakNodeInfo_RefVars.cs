using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IGameCurrBreakNodeInfo_RefVars : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Item1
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

	public string Item2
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

	public static IGameCurrBreakNodeInfo_RefVars GetRootAsIGameCurrBreakNodeInfo_RefVars(ByteBuffer _bb)
	{
		return GetRootAsIGameCurrBreakNodeInfo_RefVars(_bb, default);
	}

	public static IGameCurrBreakNodeInfo_RefVars GetRootAsIGameCurrBreakNodeInfo_RefVars(ByteBuffer _bb, IGameCurrBreakNodeInfo_RefVars obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameCurrBreakNodeInfo_RefVars __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetItem1Bytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetItem1Array()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetItem2Bytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetItem2Array()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IGameCurrBreakNodeInfo_RefVars> CreateIGameCurrBreakNodeInfo_RefVars(FlatBufferBuilder builder, StringOffset Item1Offset = default(StringOffset), StringOffset Item2Offset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddItem2(builder, Item2Offset);
		AddItem1(builder, Item1Offset);
		return EndIGameCurrBreakNodeInfo_RefVars(builder);
	}

	public static void StartIGameCurrBreakNodeInfo_RefVars(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddItem1(FlatBufferBuilder builder, StringOffset item1Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, item1Offset.Value, 0);
	}

	public static void AddItem2(FlatBufferBuilder builder, StringOffset item2Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, item2Offset.Value, 0);
	}

	public static Offset<IGameCurrBreakNodeInfo_RefVars> EndIGameCurrBreakNodeInfo_RefVars(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameCurrBreakNodeInfo_RefVars>(builder.EndTable());
	}

	public IGameCurrBreakNodeInfo_RefVarsT UnPack()
	{
		IGameCurrBreakNodeInfo_RefVarsT gameCurrBreakNodeInfo_RefVarsT = new IGameCurrBreakNodeInfo_RefVarsT();
		UnPackTo(gameCurrBreakNodeInfo_RefVarsT);
		return gameCurrBreakNodeInfo_RefVarsT;
	}

	public void UnPackTo(IGameCurrBreakNodeInfo_RefVarsT _o)
	{
		_o.Item1 = Item1;
		_o.Item2 = Item2;
	}

	public static Offset<IGameCurrBreakNodeInfo_RefVars> Pack(FlatBufferBuilder builder, IGameCurrBreakNodeInfo_RefVarsT _o)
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset item1Offset = ((_o.Item1 == null) ? default(StringOffset) : builder.CreateString(_o.Item1));
		StringOffset item2Offset = ((_o.Item2 == null) ? default(StringOffset) : builder.CreateString(_o.Item2));
		return CreateIGameCurrBreakNodeInfo_RefVars(builder, item1Offset, item2Offset);
	}
}
