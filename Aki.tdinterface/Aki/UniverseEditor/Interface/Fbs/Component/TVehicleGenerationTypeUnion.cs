using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TVehicleGenerationTypeUnion
{
	public TVehicleGenerationType Type { get; set; }

	public object Value { get; set; }

	public TVehicleGenerationTypeUnion()
	{
		Type = TVehicleGenerationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleGenerateByVehicleEntityTemplateT AsIVehicleGenerateByVehicleEntityTemplate()
	{
		return As<IVehicleGenerateByVehicleEntityTemplateT>();
	}

	public static TVehicleGenerationTypeUnion FromIVehicleGenerateByVehicleEntityTemplate(IVehicleGenerateByVehicleEntityTemplateT _ivehiclegeneratebyvehicleentitytemplate)
	{
		return new TVehicleGenerationTypeUnion
		{
			Type = TVehicleGenerationType.IVehicleGenerateByVehicleEntityTemplate,
			Value = _ivehiclegeneratebyvehicleentitytemplate
		};
	}

	public IVehicleGenerateByVehicleTeamTemplateT AsIVehicleGenerateByVehicleTeamTemplate()
	{
		return As<IVehicleGenerateByVehicleTeamTemplateT>();
	}

	public static TVehicleGenerationTypeUnion FromIVehicleGenerateByVehicleTeamTemplate(IVehicleGenerateByVehicleTeamTemplateT _ivehiclegeneratebyvehicleteamtemplate)
	{
		return new TVehicleGenerationTypeUnion
		{
			Type = TVehicleGenerationType.IVehicleGenerateByVehicleTeamTemplate,
			Value = _ivehiclegeneratebyvehicleteamtemplate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVehicleGenerationTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVehicleGenerationType.IVehicleGenerateByVehicleEntityTemplate => IVehicleGenerateByVehicleEntityTemplate.Pack(builder, _o.AsIVehicleGenerateByVehicleEntityTemplate()).Value, 
			TVehicleGenerationType.IVehicleGenerateByVehicleTeamTemplate => IVehicleGenerateByVehicleTeamTemplate.Pack(builder, _o.AsIVehicleGenerateByVehicleTeamTemplate()).Value, 
			_ => 0, 
		};
	}
}
