using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISaveConfigType_UnionUnion
{
	public ISaveConfigType_Union Type { get; set; }

	public object Value { get; set; }

	public ISaveConfigType_UnionUnion()
	{
		Type = ISaveConfigType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISaveConfigTypeT AsISaveConfigType()
	{
		return As<ISaveConfigTypeT>();
	}

	public static ISaveConfigType_UnionUnion FromISaveConfigType(ISaveConfigTypeT _isaveconfigtype)
	{
		return new ISaveConfigType_UnionUnion
		{
			Type = ISaveConfigType_Union.ISaveConfigType,
			Value = _isaveconfigtype
		};
	}

	public ISaveNewT AsISaveNew()
	{
		return As<ISaveNewT>();
	}

	public static ISaveConfigType_UnionUnion FromISaveNew(ISaveNewT _isavenew)
	{
		return new ISaveConfigType_UnionUnion
		{
			Type = ISaveConfigType_Union.ISaveNew,
			Value = _isavenew
		};
	}

	public ISavePointT AsISavePoint()
	{
		return As<ISavePointT>();
	}

	public static ISaveConfigType_UnionUnion FromISavePoint(ISavePointT _isavepoint)
	{
		return new ISaveConfigType_UnionUnion
		{
			Type = ISaveConfigType_Union.ISavePoint,
			Value = _isavepoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISaveConfigType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISaveConfigType_Union.ISaveConfigType => ISaveConfigType.Pack(builder, _o.AsISaveConfigType()).Value, 
			ISaveConfigType_Union.ISaveNew => ISaveNew.Pack(builder, _o.AsISaveNew()).Value, 
			ISaveConfigType_Union.ISavePoint => ISavePoint.Pack(builder, _o.AsISavePoint()).Value, 
			_ => 0, 
		};
	}
}
