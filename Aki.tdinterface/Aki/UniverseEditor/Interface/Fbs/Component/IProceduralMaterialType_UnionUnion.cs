using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProceduralMaterialType_UnionUnion
{
	public IProceduralMaterialType_Union Type { get; set; }

	public object Value { get; set; }

	public IProceduralMaterialType_UnionUnion()
	{
		Type = IProceduralMaterialType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProceduralMaterialTypeT AsIProceduralMaterialType()
	{
		return As<IProceduralMaterialTypeT>();
	}

	public static IProceduralMaterialType_UnionUnion FromIProceduralMaterialType(IProceduralMaterialTypeT _iproceduralmaterialtype)
	{
		return new IProceduralMaterialType_UnionUnion
		{
			Type = IProceduralMaterialType_Union.IProceduralMaterialType,
			Value = _iproceduralmaterialtype
		};
	}

	public ICustomPrimitiveDataConfigT AsICustomPrimitiveDataConfig()
	{
		return As<ICustomPrimitiveDataConfigT>();
	}

	public static IProceduralMaterialType_UnionUnion FromICustomPrimitiveDataConfig(ICustomPrimitiveDataConfigT _icustomprimitivedataconfig)
	{
		return new IProceduralMaterialType_UnionUnion
		{
			Type = IProceduralMaterialType_Union.ICustomPrimitiveDataConfig,
			Value = _icustomprimitivedataconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProceduralMaterialType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProceduralMaterialType_Union.IProceduralMaterialType => IProceduralMaterialType.Pack(builder, _o.AsIProceduralMaterialType()).Value, 
			IProceduralMaterialType_Union.ICustomPrimitiveDataConfig => ICustomPrimitiveDataConfig.Pack(builder, _o.AsICustomPrimitiveDataConfig()).Value, 
			_ => 0, 
		};
	}
}
