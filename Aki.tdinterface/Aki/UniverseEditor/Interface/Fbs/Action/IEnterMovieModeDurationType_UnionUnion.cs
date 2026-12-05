using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterMovieModeDurationType_UnionUnion
{
	public IEnterMovieModeDurationType_Union Type { get; set; }

	public object Value { get; set; }

	public IEnterMovieModeDurationType_UnionUnion()
	{
		Type = IEnterMovieModeDurationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterMovieModeDurationTypeT AsIEnterMovieModeDurationType()
	{
		return As<IEnterMovieModeDurationTypeT>();
	}

	public static IEnterMovieModeDurationType_UnionUnion FromIEnterMovieModeDurationType(IEnterMovieModeDurationTypeT _ientermoviemodedurationtype)
	{
		return new IEnterMovieModeDurationType_UnionUnion
		{
			Type = IEnterMovieModeDurationType_Union.IEnterMovieModeDurationType,
			Value = _ientermoviemodedurationtype
		};
	}

	public IWaitMovieModeBorderAnimFinishedT AsIWaitMovieModeBorderAnimFinished()
	{
		return As<IWaitMovieModeBorderAnimFinishedT>();
	}

	public static IEnterMovieModeDurationType_UnionUnion FromIWaitMovieModeBorderAnimFinished(IWaitMovieModeBorderAnimFinishedT _iwaitmoviemodeborderanimfinished)
	{
		return new IEnterMovieModeDurationType_UnionUnion
		{
			Type = IEnterMovieModeDurationType_Union.IWaitMovieModeBorderAnimFinished,
			Value = _iwaitmoviemodeborderanimfinished
		};
	}

	public IWaitMovieModeFixedTimeT AsIWaitMovieModeFixedTime()
	{
		return As<IWaitMovieModeFixedTimeT>();
	}

	public static IEnterMovieModeDurationType_UnionUnion FromIWaitMovieModeFixedTime(IWaitMovieModeFixedTimeT _iwaitmoviemodefixedtime)
	{
		return new IEnterMovieModeDurationType_UnionUnion
		{
			Type = IEnterMovieModeDurationType_Union.IWaitMovieModeFixedTime,
			Value = _iwaitmoviemodefixedtime
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnterMovieModeDurationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnterMovieModeDurationType_Union.IEnterMovieModeDurationType => IEnterMovieModeDurationType.Pack(builder, _o.AsIEnterMovieModeDurationType()).Value, 
			IEnterMovieModeDurationType_Union.IWaitMovieModeBorderAnimFinished => IWaitMovieModeBorderAnimFinished.Pack(builder, _o.AsIWaitMovieModeBorderAnimFinished()).Value, 
			IEnterMovieModeDurationType_Union.IWaitMovieModeFixedTime => IWaitMovieModeFixedTime.Pack(builder, _o.AsIWaitMovieModeFixedTime()).Value, 
			_ => 0, 
		};
	}
}
