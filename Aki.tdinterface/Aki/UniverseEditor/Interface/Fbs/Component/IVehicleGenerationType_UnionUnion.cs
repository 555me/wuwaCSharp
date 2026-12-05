using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleGenerationType_UnionUnion
{
	public IVehicleGenerationType_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleGenerationType_UnionUnion()
	{
		Type = IVehicleGenerationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleGenerationTypeT AsIVehicleGenerationType()
	{
		return As<IVehicleGenerationTypeT>();
	}

	public static IVehicleGenerationType_UnionUnion FromIVehicleGenerationType(IVehicleGenerationTypeT _ivehiclegenerationtype)
	{
		return new IVehicleGenerationType_UnionUnion
		{
			Type = IVehicleGenerationType_Union.IVehicleGenerationType,
			Value = _ivehiclegenerationtype
		};
	}

	public IVehicleGenerateByVehicleEntityTemplateT AsIVehicleGenerateByVehicleEntityTemplate()
	{
		return As<IVehicleGenerateByVehicleEntityTemplateT>();
	}

	public static IVehicleGenerationType_UnionUnion FromIVehicleGenerateByVehicleEntityTemplate(IVehicleGenerateByVehicleEntityTemplateT _ivehiclegeneratebyvehicleentitytemplate)
	{
		return new IVehicleGenerationType_UnionUnion
		{
			Type = IVehicleGenerationType_Union.IVehicleGenerateByVehicleEntityTemplate,
			Value = _ivehiclegeneratebyvehicleentitytemplate
		};
	}

	public IVehicleGenerateByVehicleTeamTemplateT AsIVehicleGenerateByVehicleTeamTemplate()
	{
		return As<IVehicleGenerateByVehicleTeamTemplateT>();
	}

	public static IVehicleGenerationType_UnionUnion FromIVehicleGenerateByVehicleTeamTemplate(IVehicleGenerateByVehicleTeamTemplateT _ivehiclegeneratebyvehicleteamtemplate)
	{
		return new IVehicleGenerationType_UnionUnion
		{
			Type = IVehicleGenerationType_Union.IVehicleGenerateByVehicleTeamTemplate,
			Value = _ivehiclegeneratebyvehicleteamtemplate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleGenerationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleGenerationType_Union.IVehicleGenerationType => IVehicleGenerationType.Pack(builder, _o.AsIVehicleGenerationType()).Value, 
			IVehicleGenerationType_Union.IVehicleGenerateByVehicleEntityTemplate => IVehicleGenerateByVehicleEntityTemplate.Pack(builder, _o.AsIVehicleGenerateByVehicleEntityTemplate()).Value, 
			IVehicleGenerationType_Union.IVehicleGenerateByVehicleTeamTemplate => IVehicleGenerateByVehicleTeamTemplate.Pack(builder, _o.AsIVehicleGenerateByVehicleTeamTemplate()).Value, 
			_ => 0, 
		};
	}
}
