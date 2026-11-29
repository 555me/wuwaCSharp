using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimelineTrackControlData_UnionUnion
{
	public ITimelineTrackControlData_Union Type { get; set; }

	public object Value { get; set; }

	public ITimelineTrackControlData_UnionUnion()
	{
		Type = ITimelineTrackControlData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimelineTrackControlDataT AsITimelineTrackControlData()
	{
		return As<ITimelineTrackControlDataT>();
	}

	public static ITimelineTrackControlData_UnionUnion FromITimelineTrackControlData(ITimelineTrackControlDataT _itimelinetrackcontroldata)
	{
		return new ITimelineTrackControlData_UnionUnion
		{
			Type = ITimelineTrackControlData_Union.ITimelineTrackControlData,
			Value = _itimelinetrackcontroldata
		};
	}

	public ISequenceTrackControlT AsISequenceTrackControl()
	{
		return As<ISequenceTrackControlT>();
	}

	public static ITimelineTrackControlData_UnionUnion FromISequenceTrackControl(ISequenceTrackControlT _isequencetrackcontrol)
	{
		return new ITimelineTrackControlData_UnionUnion
		{
			Type = ITimelineTrackControlData_Union.ISequenceTrackControl,
			Value = _isequencetrackcontrol
		};
	}

	public IEntityTrackControlT AsIEntityTrackControl()
	{
		return As<IEntityTrackControlT>();
	}

	public static ITimelineTrackControlData_UnionUnion FromIEntityTrackControl(IEntityTrackControlT _ientitytrackcontrol)
	{
		return new ITimelineTrackControlData_UnionUnion
		{
			Type = ITimelineTrackControlData_Union.IEntityTrackControl,
			Value = _ientitytrackcontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimelineTrackControlData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimelineTrackControlData_Union.ITimelineTrackControlData => ITimelineTrackControlData.Pack(builder, _o.AsITimelineTrackControlData()).Value, 
			ITimelineTrackControlData_Union.ISequenceTrackControl => ISequenceTrackControl.Pack(builder, _o.AsISequenceTrackControl()).Value, 
			ITimelineTrackControlData_Union.IEntityTrackControl => IEntityTrackControl.Pack(builder, _o.AsIEntityTrackControl()).Value, 
			_ => 0, 
		};
	}
}
