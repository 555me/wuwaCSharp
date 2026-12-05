using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNpcModelTypeUnion
{
	public TNpcModelType Type { get; set; }

	public object Value { get; set; }

	public TNpcModelTypeUnion()
	{
		Type = TNpcModelType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICombineDaNpcModelT AsICombineDaNpcModel()
	{
		return As<ICombineDaNpcModelT>();
	}

	public static TNpcModelTypeUnion FromICombineDaNpcModel(ICombineDaNpcModelT _icombinedanpcmodel)
	{
		return new TNpcModelTypeUnion
		{
			Type = TNpcModelType.ICombineDaNpcModel,
			Value = _icombinedanpcmodel
		};
	}

	public IDaNpcModelT AsIDaNpcModel()
	{
		return As<IDaNpcModelT>();
	}

	public static TNpcModelTypeUnion FromIDaNpcModel(IDaNpcModelT _idanpcmodel)
	{
		return new TNpcModelTypeUnion
		{
			Type = TNpcModelType.IDaNpcModel,
			Value = _idanpcmodel
		};
	}

	public IMeshNpcModelT AsIMeshNpcModel()
	{
		return As<IMeshNpcModelT>();
	}

	public static TNpcModelTypeUnion FromIMeshNpcModel(IMeshNpcModelT _imeshnpcmodel)
	{
		return new TNpcModelTypeUnion
		{
			Type = TNpcModelType.IMeshNpcModel,
			Value = _imeshnpcmodel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcModelTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcModelType.ICombineDaNpcModel => ICombineDaNpcModel.Pack(builder, _o.AsICombineDaNpcModel()).Value, 
			TNpcModelType.IDaNpcModel => IDaNpcModel.Pack(builder, _o.AsIDaNpcModel()).Value, 
			TNpcModelType.IMeshNpcModel => IMeshNpcModel.Pack(builder, _o.AsIMeshNpcModel()).Value, 
			_ => 0, 
		};
	}
}
