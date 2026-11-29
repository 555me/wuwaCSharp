using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TSaveConfigUnion
{
	public TSaveConfig Type { get; set; }

	public object Value { get; set; }

	public TSaveConfigUnion()
	{
		Type = TSaveConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISaveNewT AsISaveNew()
	{
		return As<ISaveNewT>();
	}

	public static TSaveConfigUnion FromISaveNew(ISaveNewT _isavenew)
	{
		return new TSaveConfigUnion
		{
			Type = TSaveConfig.ISaveNew,
			Value = _isavenew
		};
	}

	public ISavePointT AsISavePoint()
	{
		return As<ISavePointT>();
	}

	public static TSaveConfigUnion FromISavePoint(ISavePointT _isavepoint)
	{
		return new TSaveConfigUnion
		{
			Type = TSaveConfig.ISavePoint,
			Value = _isavepoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSaveConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSaveConfig.ISaveNew => ISaveNew.Pack(builder, _o.AsISaveNew()).Value, 
			TSaveConfig.ISavePoint => ISavePoint.Pack(builder, _o.AsISavePoint()).Value, 
			_ => 0, 
		};
	}
}
