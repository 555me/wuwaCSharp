using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnConfigType_UnionUnion
{
	public ISpawnConfigType_Union Type { get; set; }

	public object Value { get; set; }

	public ISpawnConfigType_UnionUnion()
	{
		Type = ISpawnConfigType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpawnConfigTypeT AsISpawnConfigType()
	{
		return As<ISpawnConfigTypeT>();
	}

	public static ISpawnConfigType_UnionUnion FromISpawnConfigType(ISpawnConfigTypeT _ispawnconfigtype)
	{
		return new ISpawnConfigType_UnionUnion
		{
			Type = ISpawnConfigType_Union.ISpawnConfigType,
			Value = _ispawnconfigtype
		};
	}

	public ITemplateMatrixT AsITemplateMatrix()
	{
		return As<ITemplateMatrixT>();
	}

	public static ISpawnConfigType_UnionUnion FromITemplateMatrix(ITemplateMatrixT _itemplatematrix)
	{
		return new ISpawnConfigType_UnionUnion
		{
			Type = ISpawnConfigType_Union.ITemplateMatrix,
			Value = _itemplatematrix
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpawnConfigType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpawnConfigType_Union.ISpawnConfigType => ISpawnConfigType.Pack(builder, _o.AsISpawnConfigType()).Value, 
			ISpawnConfigType_Union.ITemplateMatrix => ITemplateMatrix.Pack(builder, _o.AsITemplateMatrix()).Value, 
			_ => 0, 
		};
	}
}
