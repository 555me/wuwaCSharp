using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestBuffActiveCenterRange : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestBuffActiveCenterRange GetRootAsIQuestBuffActiveCenterRange(ByteBuffer _bb)
	{
		return GetRootAsIQuestBuffActiveCenterRange(_bb, default);
	}

	public static IQuestBuffActiveCenterRange GetRootAsIQuestBuffActiveCenterRange(ByteBuffer _bb, IQuestBuffActiveCenterRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestBuffActiveCenterRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestBuffActiveCenterRange> CreateIQuestBuffActiveCenterRange(FlatBufferBuilder builder, Offset<IVectorInfo> CheckPointOffset = default(Offset<IVectorInfo>), int CheckEnterRange = 0, int CheckLeaveRange = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCheckLeaveRange(builder, CheckLeaveRange);
		AddCheckEnterRange(builder, CheckEnterRange);
		AddCheckPoint(builder, CheckPointOffset);
		return EndIQuestBuffActiveCenterRange(builder);
	}

	public static void StartIQuestBuffActiveCenterRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IQuestBuffActiveCenterRange> EndIQuestBuffActiveCenterRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestBuffActiveCenterRange>(builder.EndTable());
	}

	public IQuestBuffActiveCenterRangeT UnPack()
	{
		IQuestBuffActiveCenterRangeT questBuffActiveCenterRangeT = new IQuestBuffActiveCenterRangeT();
		UnPackTo(questBuffActiveCenterRangeT);
		return questBuffActiveCenterRangeT;
	}

	public void UnPackTo(IQuestBuffActiveCenterRangeT _o)
	{
		_o.CheckPoint = (CheckPoint.HasValue ? CheckPoint.Value.UnPack() : null);
		_o.CheckEnterRange = CheckEnterRange;
		_o.CheckLeaveRange = CheckLeaveRange;
	}

	public static Offset<IQuestBuffActiveCenterRange> Pack(FlatBufferBuilder builder, IQuestBuffActiveCenterRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> checkPointOffset = ((_o.CheckPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CheckPoint));
		return CreateIQuestBuffActiveCenterRange(builder, checkPointOffset, _o.CheckEnterRange, _o.CheckLeaveRange);
	}
}
