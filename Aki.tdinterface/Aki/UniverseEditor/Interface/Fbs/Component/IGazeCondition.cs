using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGazeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GazeInDistance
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

	public IConeTriggerShape? ScanRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConeTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IGazeCondition GetRootAsIGazeCondition(ByteBuffer _bb)
	{
		return GetRootAsIGazeCondition(_bb, default);
	}

	public static IGazeCondition GetRootAsIGazeCondition(ByteBuffer _bb, IGazeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGazeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGazeCondition> CreateIGazeCondition(FlatBufferBuilder builder, int GazeInDistance = 0, Offset<IConeTriggerShape> ScanRangeOffset = default(Offset<IConeTriggerShape>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddScanRange(builder, ScanRangeOffset);
		AddGazeInDistance(builder, GazeInDistance);
		AddNullMask(builder, NullMask);
		return EndIGazeCondition(builder);
	}

	public static void StartIGazeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddGazeInDistance(FlatBufferBuilder builder, int gazeInDistance)
	{
		builder.AddInt(0, gazeInDistance, 0);
	}

	public static void AddScanRange(FlatBufferBuilder builder, Offset<IConeTriggerShape> scanRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, scanRangeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IGazeCondition> EndIGazeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGazeCondition>(builder.EndTable());
	}

	public IGazeConditionT UnPack()
	{
		IGazeConditionT gazeConditionT = new IGazeConditionT();
		UnPackTo(gazeConditionT);
		return gazeConditionT;
	}

	public void UnPackTo(IGazeConditionT _o)
	{
		_o.GazeInDistance = GazeInDistance;
		_o.ScanRange = (ScanRange.HasValue ? ScanRange.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGazeCondition> Pack(FlatBufferBuilder builder, IGazeConditionT _o)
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
		Offset<IConeTriggerShape> scanRangeOffset = ((_o.ScanRange == null) ? default(Offset<IConeTriggerShape>) : IConeTriggerShape.Pack(builder, _o.ScanRange));
		return CreateIGazeCondition(builder, _o.GazeInDistance, scanRangeOffset, _o.NullMask);
	}
}
