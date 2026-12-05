using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleRefreshPosition_UnionUnion
{
	public ITimeScheduleRefreshPosition_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeScheduleRefreshPosition_UnionUnion()
	{
		Type = ITimeScheduleRefreshPosition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeScheduleRefreshPositionT AsITimeScheduleRefreshPosition()
	{
		return As<ITimeScheduleRefreshPositionT>();
	}

	public static ITimeScheduleRefreshPosition_UnionUnion FromITimeScheduleRefreshPosition(ITimeScheduleRefreshPositionT _itimeschedulerefreshposition)
	{
		return new ITimeScheduleRefreshPosition_UnionUnion
		{
			Type = ITimeScheduleRefreshPosition_Union.ITimeScheduleRefreshPosition,
			Value = _itimeschedulerefreshposition
		};
	}

	public ITimeScheduleFixedPositionsT AsITimeScheduleFixedPositions()
	{
		return As<ITimeScheduleFixedPositionsT>();
	}

	public static ITimeScheduleRefreshPosition_UnionUnion FromITimeScheduleFixedPositions(ITimeScheduleFixedPositionsT _itimeschedulefixedpositions)
	{
		return new ITimeScheduleRefreshPosition_UnionUnion
		{
			Type = ITimeScheduleRefreshPosition_Union.ITimeScheduleFixedPositions,
			Value = _itimeschedulefixedpositions
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeScheduleRefreshPosition_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeScheduleRefreshPosition_Union.ITimeScheduleRefreshPosition => ITimeScheduleRefreshPosition.Pack(builder, _o.AsITimeScheduleRefreshPosition()).Value, 
			ITimeScheduleRefreshPosition_Union.ITimeScheduleFixedPositions => ITimeScheduleFixedPositions.Pack(builder, _o.AsITimeScheduleFixedPositions()).Value, 
			_ => 0, 
		};
	}
}
