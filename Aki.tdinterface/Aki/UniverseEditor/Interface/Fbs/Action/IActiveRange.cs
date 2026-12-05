using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActiveRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? CheckPoint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CheckEnterRange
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

	public int CheckLeaveRange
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

	public bool AllowRangeExceed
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

	public static IActiveRange GetRootAsIActiveRange(ByteBuffer _bb)
	{
		return GetRootAsIActiveRange(_bb, default);
	}

	public static IActiveRange GetRootAsIActiveRange(ByteBuffer _bb, IActiveRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActiveRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActiveRange> CreateIActiveRange(FlatBufferBuilder builder, Offset<IVectorInfo> CheckPointOffset = default(Offset<IVectorInfo>), int CheckEnterRange = 0, int CheckLeaveRange = 0, bool AllowRangeExceed = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCheckLeaveRange(builder, CheckLeaveRange);
		AddCheckEnterRange(builder, CheckEnterRange);
		AddCheckPoint(builder, CheckPointOffset);
		AddNullMask(builder, NullMask);
		AddAllowRangeExceed(builder, AllowRangeExceed);
		return EndIActiveRange(builder);
	}

	public static void StartIActiveRange(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddCheckPoint(FlatBufferBuilder builder, Offset<IVectorInfo> checkPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, checkPointOffset.Value, 0);
	}

	public static void AddCheckEnterRange(FlatBufferBuilder builder, int checkEnterRange)
	{
		builder.AddInt(1, checkEnterRange, 0);
	}

	public static void AddCheckLeaveRange(FlatBufferBuilder builder, int checkLeaveRange)
	{
		builder.AddInt(2, checkLeaveRange, 0);
	}

	public static void AddAllowRangeExceed(FlatBufferBuilder builder, bool allowRangeExceed)
	{
		builder.AddBool(3, allowRangeExceed, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IActiveRange> EndIActiveRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActiveRange>(builder.EndTable());
	}

	public IActiveRangeT UnPack()
	{
		IActiveRangeT activeRangeT = new IActiveRangeT();
		UnPackTo(activeRangeT);
		return activeRangeT;
	}

	public void UnPackTo(IActiveRangeT _o)
	{
		_o.CheckPoint = (CheckPoint.HasValue ? CheckPoint.Value.UnPack() : null);
		_o.CheckEnterRange = CheckEnterRange;
		_o.CheckLeaveRange = CheckLeaveRange;
		_o.AllowRangeExceed = AllowRangeExceed;
		_o.NullMask = NullMask;
	}

	public static Offset<IActiveRange> Pack(FlatBufferBuilder builder, IActiveRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> checkPointOffset = ((_o.CheckPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CheckPoint));
		return CreateIActiveRange(builder, checkPointOffset, _o.CheckEnterRange, _o.CheckLeaveRange, _o.AllowRangeExceed, _o.NullMask);
	}
}
