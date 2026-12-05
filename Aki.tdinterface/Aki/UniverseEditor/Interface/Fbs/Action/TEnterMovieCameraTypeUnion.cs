using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TEnterMovieCameraTypeUnion
{
	public TEnterMovieCameraType Type { get; set; }

	public object Value { get; set; }

	public TEnterMovieCameraTypeUnion()
	{
		Type = TEnterMovieCameraType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterCommonMovieCameraT AsIEnterCommonMovieCamera()
	{
		return As<IEnterCommonMovieCameraT>();
	}

	public static TEnterMovieCameraTypeUnion FromIEnterCommonMovieCamera(IEnterCommonMovieCameraT _ientercommonmoviecamera)
	{
		return new TEnterMovieCameraTypeUnion
		{
			Type = TEnterMovieCameraType.IEnterCommonMovieCamera,
			Value = _ientercommonmoviecamera
		};
	}

	public IEnterRandomMovieCameraT AsIEnterRandomMovieCamera()
	{
		return As<IEnterRandomMovieCameraT>();
	}

	public static TEnterMovieCameraTypeUnion FromIEnterRandomMovieCamera(IEnterRandomMovieCameraT _ienterrandommoviecamera)
	{
		return new TEnterMovieCameraTypeUnion
		{
			Type = TEnterMovieCameraType.IEnterRandomMovieCamera,
			Value = _ienterrandommoviecamera
		};
	}

	public IEnterSpecMovieCameraT AsIEnterSpecMovieCamera()
	{
		return As<IEnterSpecMovieCameraT>();
	}

	public static TEnterMovieCameraTypeUnion FromIEnterSpecMovieCamera(IEnterSpecMovieCameraT _ienterspecmoviecamera)
	{
		return new TEnterMovieCameraTypeUnion
		{
			Type = TEnterMovieCameraType.IEnterSpecMovieCamera,
			Value = _ienterspecmoviecamera
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnterMovieCameraTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnterMovieCameraType.IEnterCommonMovieCamera => IEnterCommonMovieCamera.Pack(builder, _o.AsIEnterCommonMovieCamera()).Value, 
			TEnterMovieCameraType.IEnterRandomMovieCamera => IEnterRandomMovieCamera.Pack(builder, _o.AsIEnterRandomMovieCamera()).Value, 
			TEnterMovieCameraType.IEnterSpecMovieCamera => IEnterSpecMovieCamera.Pack(builder, _o.AsIEnterSpecMovieCamera()).Value, 
			_ => 0, 
		};
	}
}
