using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterMovieCameraType_UnionUnion
{
	public IEnterMovieCameraType_Union Type { get; set; }

	public object Value { get; set; }

	public IEnterMovieCameraType_UnionUnion()
	{
		Type = IEnterMovieCameraType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterMovieCameraTypeT AsIEnterMovieCameraType()
	{
		return As<IEnterMovieCameraTypeT>();
	}

	public static IEnterMovieCameraType_UnionUnion FromIEnterMovieCameraType(IEnterMovieCameraTypeT _ientermoviecameratype)
	{
		return new IEnterMovieCameraType_UnionUnion
		{
			Type = IEnterMovieCameraType_Union.IEnterMovieCameraType,
			Value = _ientermoviecameratype
		};
	}

	public IEnterCommonMovieCameraT AsIEnterCommonMovieCamera()
	{
		return As<IEnterCommonMovieCameraT>();
	}

	public static IEnterMovieCameraType_UnionUnion FromIEnterCommonMovieCamera(IEnterCommonMovieCameraT _ientercommonmoviecamera)
	{
		return new IEnterMovieCameraType_UnionUnion
		{
			Type = IEnterMovieCameraType_Union.IEnterCommonMovieCamera,
			Value = _ientercommonmoviecamera
		};
	}

	public IEnterSpecMovieCameraT AsIEnterSpecMovieCamera()
	{
		return As<IEnterSpecMovieCameraT>();
	}

	public static IEnterMovieCameraType_UnionUnion FromIEnterSpecMovieCamera(IEnterSpecMovieCameraT _ienterspecmoviecamera)
	{
		return new IEnterMovieCameraType_UnionUnion
		{
			Type = IEnterMovieCameraType_Union.IEnterSpecMovieCamera,
			Value = _ienterspecmoviecamera
		};
	}

	public IEnterRandomMovieCameraT AsIEnterRandomMovieCamera()
	{
		return As<IEnterRandomMovieCameraT>();
	}

	public static IEnterMovieCameraType_UnionUnion FromIEnterRandomMovieCamera(IEnterRandomMovieCameraT _ienterrandommoviecamera)
	{
		return new IEnterMovieCameraType_UnionUnion
		{
			Type = IEnterMovieCameraType_Union.IEnterRandomMovieCamera,
			Value = _ienterrandommoviecamera
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnterMovieCameraType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnterMovieCameraType_Union.IEnterMovieCameraType => IEnterMovieCameraType.Pack(builder, _o.AsIEnterMovieCameraType()).Value, 
			IEnterMovieCameraType_Union.IEnterCommonMovieCamera => IEnterCommonMovieCamera.Pack(builder, _o.AsIEnterCommonMovieCamera()).Value, 
			IEnterMovieCameraType_Union.IEnterSpecMovieCamera => IEnterSpecMovieCamera.Pack(builder, _o.AsIEnterSpecMovieCamera()).Value, 
			IEnterMovieCameraType_Union.IEnterRandomMovieCamera => IEnterRandomMovieCamera.Pack(builder, _o.AsIEnterRandomMovieCamera()).Value, 
			_ => 0, 
		};
	}
}
