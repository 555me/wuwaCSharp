using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Test;

public struct ITestSummary : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Total
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Passed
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

	public int Failed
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

	public bool IsRequiredCaseAllPassed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Time
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ErrorMsg
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ITestSummary GetRootAsITestSummary(ByteBuffer _bb)
	{
		return GetRootAsITestSummary(_bb, default);
	}

	public static ITestSummary GetRootAsITestSummary(ByteBuffer _bb, ITestSummary obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITestSummary __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetErrorMsgBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetErrorMsgArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<ITestSummary> CreateITestSummary(FlatBufferBuilder builder, int Total = 0, int Passed = 0, int Failed = 0, bool IsRequiredCaseAllPassed = false, int Time = 0, StringOffset ErrorMsgOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddErrorMsg(builder, ErrorMsgOffset);
		AddTime(builder, Time);
		AddFailed(builder, Failed);
		AddPassed(builder, Passed);
		AddTotal(builder, Total);
		AddNullMask(builder, NullMask);
		AddIsRequiredCaseAllPassed(builder, IsRequiredCaseAllPassed);
		return EndITestSummary(builder);
	}

	public static void StartITestSummary(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddTotal(FlatBufferBuilder builder, int total)
	{
		builder.AddInt(0, total, 0);
	}

	public static void AddPassed(FlatBufferBuilder builder, int passed)
	{
		builder.AddInt(1, passed, 0);
	}

	public static void AddFailed(FlatBufferBuilder builder, int failed)
	{
		builder.AddInt(2, failed, 0);
	}

	public static void AddIsRequiredCaseAllPassed(FlatBufferBuilder builder, bool isRequiredCaseAllPassed)
	{
		builder.AddBool(3, isRequiredCaseAllPassed, false);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(4, time, 0);
	}

	public static void AddErrorMsg(FlatBufferBuilder builder, StringOffset errorMsgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, errorMsgOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ITestSummary> EndITestSummary(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITestSummary>(builder.EndTable());
	}

	public ITestSummaryT UnPack()
	{
		ITestSummaryT testSummaryT = new ITestSummaryT();
		UnPackTo(testSummaryT);
		return testSummaryT;
	}

	public void UnPackTo(ITestSummaryT _o)
	{
		_o.Total = Total;
		_o.Passed = Passed;
		_o.Failed = Failed;
		_o.IsRequiredCaseAllPassed = IsRequiredCaseAllPassed;
		_o.Time = Time;
		_o.ErrorMsg = ErrorMsg;
		_o.NullMask = NullMask;
	}

	public static Offset<ITestSummary> Pack(FlatBufferBuilder builder, ITestSummaryT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset errorMsgOffset = ((_o.ErrorMsg == null) ? default(StringOffset) : builder.CreateString(_o.ErrorMsg));
		return CreateITestSummary(builder, _o.Total, _o.Passed, _o.Failed, _o.IsRequiredCaseAllPassed, _o.Time, errorMsgOffset, _o.NullMask);
	}
}
