using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TEnterMovieModeDurationTypeUnion
{
	public TEnterMovieModeDurationType Type { get; set; }

	public object Value { get; set; }

	public TEnterMovieModeDurationTypeUnion()
	{
		Type = TEnterMovieModeDurationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWaitMovieModeBorderAnimFinishedT AsIWaitMovieModeBorderAnimFinished()
	{
		return As<IWaitMovieModeBorderAnimFinishedT>();
	}

	public static TEnterMovieModeDurationTypeUnion FromIWaitMovieModeBorderAnimFinished(IWaitMovieModeBorderAnimFinishedT _iwaitmoviemodeborderanimfinished)
	{
		return new TEnterMovieModeDurationTypeUnion
		{
			Type = TEnterMovieModeDurationType.IWaitMovieModeBorderAnimFinished,
			Value = _iwaitmoviemodeborderanimfinished
		};
	}

	public IWaitMovieModeFixedTimeT AsIWaitMovieModeFixedTime()
	{
		return As<IWaitMovieModeFixedTimeT>();
	}

	public static TEnterMovieModeDurationTypeUnion FromIWaitMovieModeFixedTime(IWaitMovieModeFixedTimeT _iwaitmoviemodefixedtime)
	{
		return new TEnterMovieModeDurationTypeUnion
		{
			Type = TEnterMovieModeDurationType.IWaitMovieModeFixedTime,
			Value = _iwaitmoviemodefixedtime
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnterMovieModeDurationTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnterMovieModeDurationType.IWaitMovieModeBorderAnimFinished => IWaitMovieModeBorderAnimFinished.Pack(builder, _o.AsIWaitMovieModeBorderAnimFinished()).Value, 
			TEnterMovieModeDurationType.IWaitMovieModeFixedTime => IWaitMovieModeFixedTime.Pack(builder, _o.AsIWaitMovieModeFixedTime()).Value, 
			_ => 0, 
		};
	}
}
