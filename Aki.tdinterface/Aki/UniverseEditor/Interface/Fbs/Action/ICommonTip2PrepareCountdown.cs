using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonTip2PrepareCountdown : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTip2Type Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTip2Type.PrepareCountdown;
			}
			return (ECommonTip2Type)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CountDownNum
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TidCountDownTxt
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

	public ECountDownUiStyle UiStyle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECountDownUiStyle.Common;
			}
			return (ECountDownUiStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsBlockPlayer
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ICommonTip2PrepareCountdown GetRootAsICommonTip2PrepareCountdown(ByteBuffer _bb)
	{
		return GetRootAsICommonTip2PrepareCountdown(_bb, default);
	}

	public static ICommonTip2PrepareCountdown GetRootAsICommonTip2PrepareCountdown(ByteBuffer _bb, ICommonTip2PrepareCountdown obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonTip2PrepareCountdown __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidCountDownTxtBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidCountDownTxtArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ICommonTip2PrepareCountdown> CreateICommonTip2PrepareCountdown(FlatBufferBuilder builder, ECommonTip2Type Type = ECommonTip2Type.PrepareCountdown, int CountDownNum = 0, StringOffset TidCountDownTxtOffset = default(StringOffset), ECountDownUiStyle UiStyle = ECountDownUiStyle.Common, bool IsBlockPlayer = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTidCountDownTxt(builder, TidCountDownTxtOffset);
		AddCountDownNum(builder, CountDownNum);
		AddNullMask(builder, NullMask);
		AddIsBlockPlayer(builder, IsBlockPlayer);
		AddUiStyle(builder, UiStyle);
		AddType(builder, Type);
		return EndICommonTip2PrepareCountdown(builder);
	}

	public static void StartICommonTip2PrepareCountdown(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTip2Type type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCountDownNum(FlatBufferBuilder builder, int countDownNum)
	{
		builder.AddInt(1, countDownNum, 0);
	}

	public static void AddTidCountDownTxt(FlatBufferBuilder builder, StringOffset tidCountDownTxtOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidCountDownTxtOffset.Value, 0);
	}

	public static void AddUiStyle(FlatBufferBuilder builder, ECountDownUiStyle uiStyle)
	{
		builder.AddByte(3, (byte)uiStyle, (byte)0);
	}

	public static void AddIsBlockPlayer(FlatBufferBuilder builder, bool isBlockPlayer)
	{
		builder.AddBool(4, isBlockPlayer, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICommonTip2PrepareCountdown> EndICommonTip2PrepareCountdown(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonTip2PrepareCountdown>(builder.EndTable());
	}

	public ICommonTip2PrepareCountdownT UnPack()
	{
		ICommonTip2PrepareCountdownT commonTip2PrepareCountdownT = new ICommonTip2PrepareCountdownT();
		UnPackTo(commonTip2PrepareCountdownT);
		return commonTip2PrepareCountdownT;
	}

	public void UnPackTo(ICommonTip2PrepareCountdownT _o)
	{
		_o.Type = Type;
		_o.CountDownNum = CountDownNum;
		_o.TidCountDownTxt = TidCountDownTxt;
		_o.UiStyle = UiStyle;
		_o.IsBlockPlayer = IsBlockPlayer;
		_o.NullMask = NullMask;
	}

	public static Offset<ICommonTip2PrepareCountdown> Pack(FlatBufferBuilder builder, ICommonTip2PrepareCountdownT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidCountDownTxtOffset = ((_o.TidCountDownTxt == null) ? default(StringOffset) : builder.CreateString(_o.TidCountDownTxt));
		return CreateICommonTip2PrepareCountdown(builder, _o.Type, _o.CountDownNum, tidCountDownTxtOffset, _o.UiStyle, _o.IsBlockPlayer, _o.NullMask);
	}
}
