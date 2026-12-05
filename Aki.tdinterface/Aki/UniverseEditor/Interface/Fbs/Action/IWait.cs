using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWait : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Min
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool BanInput
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVarInterval? WaitInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVarInterval).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IWait GetRootAsIWait(ByteBuffer _bb)
	{
		return GetRootAsIWait(_bb, default);
	}

	public static IWait GetRootAsIWait(ByteBuffer _bb, IWait obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWait __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWait> CreateIWait(FlatBufferBuilder builder, float Min = 0f, float Time = 0f, bool BanInput = false, Offset<IVarInterval> WaitIntervalOffset = default(Offset<IVarInterval>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddWaitInterval(builder, WaitIntervalOffset);
		AddTime(builder, Time);
		AddMin(builder, Min);
		AddNullMask(builder, NullMask);
		AddBanInput(builder, BanInput);
		return EndIWait(builder);
	}

	public static void StartIWait(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMin(FlatBufferBuilder builder, float min)
	{
		builder.AddFloat(0, min, 0.0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(1, time, 0.0);
	}

	public static void AddBanInput(FlatBufferBuilder builder, bool banInput)
	{
		builder.AddBool(2, banInput, false);
	}

	public static void AddWaitInterval(FlatBufferBuilder builder, Offset<IVarInterval> waitIntervalOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, waitIntervalOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IWait> EndIWait(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWait>(builder.EndTable());
	}

	public IWaitT UnPack()
	{
		IWaitT waitT = new IWaitT();
		UnPackTo(waitT);
		return waitT;
	}

	public void UnPackTo(IWaitT _o)
	{
		_o.Min = Min;
		_o.Time = Time;
		_o.BanInput = BanInput;
		_o.WaitInterval = (WaitInterval.HasValue ? WaitInterval.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IWait> Pack(FlatBufferBuilder builder, IWaitT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVarInterval> waitIntervalOffset = ((_o.WaitInterval == null) ? default(Offset<IVarInterval>) : IVarInterval.Pack(builder, _o.WaitInterval));
		return CreateIWait(builder, _o.Min, _o.Time, _o.BanInput, waitIntervalOffset, _o.NullMask);
	}
}
