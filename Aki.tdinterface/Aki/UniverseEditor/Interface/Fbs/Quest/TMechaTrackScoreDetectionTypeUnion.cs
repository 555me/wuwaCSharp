using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TMechaTrackScoreDetectionTypeUnion
{
	public TMechaTrackScoreDetectionType Type { get; set; }

	public object Value { get; set; }

	public TMechaTrackScoreDetectionTypeUnion()
	{
		Type = TMechaTrackScoreDetectionType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechaTrackScoreMechanismStateT AsIMechaTrackScoreMechanismState()
	{
		return As<IMechaTrackScoreMechanismStateT>();
	}

	public static TMechaTrackScoreDetectionTypeUnion FromIMechaTrackScoreMechanismState(IMechaTrackScoreMechanismStateT _imechatrackscoremechanismstate)
	{
		return new TMechaTrackScoreDetectionTypeUnion
		{
			Type = TMechaTrackScoreDetectionType.IMechaTrackScoreMechanismState,
			Value = _imechatrackscoremechanismstate
		};
	}

	public IMechaTrackScoreStuntActionT AsIMechaTrackScoreStuntAction()
	{
		return As<IMechaTrackScoreStuntActionT>();
	}

	public static TMechaTrackScoreDetectionTypeUnion FromIMechaTrackScoreStuntAction(IMechaTrackScoreStuntActionT _imechatrackscorestuntaction)
	{
		return new TMechaTrackScoreDetectionTypeUnion
		{
			Type = TMechaTrackScoreDetectionType.IMechaTrackScoreStuntAction,
			Value = _imechatrackscorestuntaction
		};
	}

	public IMechaTrackScoreTagDetectionT AsIMechaTrackScoreTagDetection()
	{
		return As<IMechaTrackScoreTagDetectionT>();
	}

	public static TMechaTrackScoreDetectionTypeUnion FromIMechaTrackScoreTagDetection(IMechaTrackScoreTagDetectionT _imechatrackscoretagdetection)
	{
		return new TMechaTrackScoreDetectionTypeUnion
		{
			Type = TMechaTrackScoreDetectionType.IMechaTrackScoreTagDetection,
			Value = _imechatrackscoretagdetection
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMechaTrackScoreDetectionTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMechaTrackScoreDetectionType.IMechaTrackScoreMechanismState => IMechaTrackScoreMechanismState.Pack(builder, _o.AsIMechaTrackScoreMechanismState()).Value, 
			TMechaTrackScoreDetectionType.IMechaTrackScoreStuntAction => IMechaTrackScoreStuntAction.Pack(builder, _o.AsIMechaTrackScoreStuntAction()).Value, 
			TMechaTrackScoreDetectionType.IMechaTrackScoreTagDetection => IMechaTrackScoreTagDetection.Pack(builder, _o.AsIMechaTrackScoreTagDetection()).Value, 
			_ => 0, 
		};
	}
}
