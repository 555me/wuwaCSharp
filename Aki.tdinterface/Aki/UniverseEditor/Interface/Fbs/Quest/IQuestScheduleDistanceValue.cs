using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleDistanceValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(Aki.UniverseEditor.Interface.Fbs.Action.IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EDistanceMeasureMode DistanceMeasureMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EDistanceMeasureMode.Horizontal;
			}
			return (EDistanceMeasureMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestScheduleDistanceValue GetRootAsIQuestScheduleDistanceValue(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleDistanceValue(_bb, default);
	}

	public static IQuestScheduleDistanceValue GetRootAsIQuestScheduleDistanceValue(ByteBuffer _bb, IQuestScheduleDistanceValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleDistanceValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestScheduleDistanceValue> CreateIQuestScheduleDistanceValue(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> PosOffset = default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>), EDistanceMeasureMode DistanceMeasureMode = EDistanceMeasureMode.Horizontal)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPos(builder, PosOffset);
		AddDistanceMeasureMode(builder, DistanceMeasureMode);
		AddType(builder, Type);
		return EndIQuestScheduleDistanceValue(builder);
	}

	public static void StartIQuestScheduleDistanceValue(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static void AddDistanceMeasureMode(FlatBufferBuilder builder, EDistanceMeasureMode distanceMeasureMode)
	{
		builder.AddByte(2, (byte)distanceMeasureMode, (byte)0);
	}

	public static Offset<IQuestScheduleDistanceValue> EndIQuestScheduleDistanceValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleDistanceValue>(builder.EndTable());
	}

	public IQuestScheduleDistanceValueT UnPack()
	{
		IQuestScheduleDistanceValueT questScheduleDistanceValueT = new IQuestScheduleDistanceValueT();
		UnPackTo(questScheduleDistanceValueT);
		return questScheduleDistanceValueT;
	}

	public void UnPackTo(IQuestScheduleDistanceValueT _o)
	{
		_o.Type = Type;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.DistanceMeasureMode = DistanceMeasureMode;
	}

	public static Offset<IQuestScheduleDistanceValue> Pack(FlatBufferBuilder builder, IQuestScheduleDistanceValueT _o)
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
		Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> posOffset = ((_o.Pos == null) ? default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>) : Aki.UniverseEditor.Interface.Fbs.Action.IPosA.Pack(builder, _o.Pos));
		return CreateIQuestScheduleDistanceValue(builder, _o.Type, posOffset, _o.DistanceMeasureMode);
	}
}
