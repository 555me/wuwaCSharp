using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTimelineTrackControlConfigUnion
{
	public TTimelineTrackControlConfig Type { get; set; }

	public object Value { get; set; }

	public TTimelineTrackControlConfigUnion()
	{
		Type = TTimelineTrackControlConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityTrackControlT AsIEntityTrackControl()
	{
		return As<IEntityTrackControlT>();
	}

	public static TTimelineTrackControlConfigUnion FromIEntityTrackControl(IEntityTrackControlT _ientitytrackcontrol)
	{
		return new TTimelineTrackControlConfigUnion
		{
			Type = TTimelineTrackControlConfig.IEntityTrackControl,
			Value = _ientitytrackcontrol
		};
	}

	public ISequenceTrackControlT AsISequenceTrackControl()
	{
		return As<ISequenceTrackControlT>();
	}

	public static TTimelineTrackControlConfigUnion FromISequenceTrackControl(ISequenceTrackControlT _isequencetrackcontrol)
	{
		return new TTimelineTrackControlConfigUnion
		{
			Type = TTimelineTrackControlConfig.ISequenceTrackControl,
			Value = _isequencetrackcontrol
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTimelineTrackControlConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTimelineTrackControlConfig.IEntityTrackControl => IEntityTrackControl.Pack(builder, _o.AsIEntityTrackControl()).Value, 
			TTimelineTrackControlConfig.ISequenceTrackControl => ISequenceTrackControl.Pack(builder, _o.AsISequenceTrackControl()).Value, 
			_ => 0, 
		};
	}
}
