using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAwakePosType_UnionUnion
{
	public IAwakePosType_Union Type { get; set; }

	public object Value { get; set; }

	public IAwakePosType_UnionUnion()
	{
		Type = IAwakePosType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAwakePosTypeT AsIAwakePosType()
	{
		return As<IAwakePosTypeT>();
	}

	public static IAwakePosType_UnionUnion FromIAwakePosType(IAwakePosTypeT _iawakepostype)
	{
		return new IAwakePosType_UnionUnion
		{
			Type = IAwakePosType_Union.IAwakePosType,
			Value = _iawakepostype
		};
	}

	public IAwakeWithTransformVarT AsIAwakeWithTransformVar()
	{
		return As<IAwakeWithTransformVarT>();
	}

	public static IAwakePosType_UnionUnion FromIAwakeWithTransformVar(IAwakeWithTransformVarT _iawakewithtransformvar)
	{
		return new IAwakePosType_UnionUnion
		{
			Type = IAwakePosType_Union.IAwakeWithTransformVar,
			Value = _iawakewithtransformvar
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAwakePosType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAwakePosType_Union.IAwakePosType => IAwakePosType.Pack(builder, _o.AsIAwakePosType()).Value, 
			IAwakePosType_Union.IAwakeWithTransformVar => IAwakeWithTransformVar.Pack(builder, _o.AsIAwakeWithTransformVar()).Value, 
			_ => 0, 
		};
	}
}
