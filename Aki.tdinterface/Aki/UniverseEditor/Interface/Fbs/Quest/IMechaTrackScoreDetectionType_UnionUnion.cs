using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMechaTrackScoreDetectionType_UnionUnion
{
	public IMechaTrackScoreDetectionType_Union Type { get; set; }

	public object Value { get; set; }

	public IMechaTrackScoreDetectionType_UnionUnion()
	{
		Type = IMechaTrackScoreDetectionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechaTrackScoreDetectionTypeT AsIMechaTrackScoreDetectionType()
	{
		return As<IMechaTrackScoreDetectionTypeT>();
	}

	public static IMechaTrackScoreDetectionType_UnionUnion FromIMechaTrackScoreDetectionType(IMechaTrackScoreDetectionTypeT _imechatrackscoredetectiontype)
	{
		return new IMechaTrackScoreDetectionType_UnionUnion
		{
			Type = IMechaTrackScoreDetectionType_Union.IMechaTrackScoreDetectionType,
			Value = _imechatrackscoredetectiontype
		};
	}

	public IMechaTrackScoreStuntActionT AsIMechaTrackScoreStuntAction()
	{
		return As<IMechaTrackScoreStuntActionT>();
	}

	public static IMechaTrackScoreDetectionType_UnionUnion FromIMechaTrackScoreStuntAction(IMechaTrackScoreStuntActionT _imechatrackscorestuntaction)
	{
		return new IMechaTrackScoreDetectionType_UnionUnion
		{
			Type = IMechaTrackScoreDetectionType_Union.IMechaTrackScoreStuntAction,
			Value = _imechatrackscorestuntaction
		};
	}

	public IMechaTrackScoreMechanismStateT AsIMechaTrackScoreMechanismState()
	{
		return As<IMechaTrackScoreMechanismStateT>();
	}

	public static IMechaTrackScoreDetectionType_UnionUnion FromIMechaTrackScoreMechanismState(IMechaTrackScoreMechanismStateT _imechatrackscoremechanismstate)
	{
		return new IMechaTrackScoreDetectionType_UnionUnion
		{
			Type = IMechaTrackScoreDetectionType_Union.IMechaTrackScoreMechanismState,
			Value = _imechatrackscoremechanismstate
		};
	}

	public IMechaTrackScoreTagDetectionT AsIMechaTrackScoreTagDetection()
	{
		return As<IMechaTrackScoreTagDetectionT>();
	}

	public static IMechaTrackScoreDetectionType_UnionUnion FromIMechaTrackScoreTagDetection(IMechaTrackScoreTagDetectionT _imechatrackscoretagdetection)
	{
		return new IMechaTrackScoreDetectionType_UnionUnion
		{
			Type = IMechaTrackScoreDetectionType_Union.IMechaTrackScoreTagDetection,
			Value = _imechatrackscoretagdetection
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMechaTrackScoreDetectionType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreDetectionType => IMechaTrackScoreDetectionType.Pack(builder, _o.AsIMechaTrackScoreDetectionType()).Value, 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreStuntAction => IMechaTrackScoreStuntAction.Pack(builder, _o.AsIMechaTrackScoreStuntAction()).Value, 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreMechanismState => IMechaTrackScoreMechanismState.Pack(builder, _o.AsIMechaTrackScoreMechanismState()).Value, 
			IMechaTrackScoreDetectionType_Union.IMechaTrackScoreTagDetection => IMechaTrackScoreTagDetection.Pack(builder, _o.AsIMechaTrackScoreTagDetection()).Value, 
			_ => 0, 
		};
	}
}
