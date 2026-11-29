using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGoalActDataUnion
{
	public TGoalActData Type { get; set; }

	public object Value { get; set; }

	public TGoalActDataUnion()
	{
		Type = TGoalActData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDiscardForEnergyToDeployTypeT AsIDiscardForEnergyToDeployType()
	{
		return As<IDiscardForEnergyToDeployTypeT>();
	}

	public static TGoalActDataUnion FromIDiscardForEnergyToDeployType(IDiscardForEnergyToDeployTypeT _idiscardforenergytodeploytype)
	{
		return new TGoalActDataUnion
		{
			Type = TGoalActData.IDiscardForEnergyToDeployType,
			Value = _idiscardforenergytodeploytype
		};
	}

	public IDiscardForEnergyToEvolutionTypeT AsIDiscardForEnergyToEvolutionType()
	{
		return As<IDiscardForEnergyToEvolutionTypeT>();
	}

	public static TGoalActDataUnion FromIDiscardForEnergyToEvolutionType(IDiscardForEnergyToEvolutionTypeT _idiscardforenergytoevolutiontype)
	{
		return new TGoalActDataUnion
		{
			Type = TGoalActData.IDiscardForEnergyToEvolutionType,
			Value = _idiscardforenergytoevolutiontype
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGoalActDataUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGoalActData.IDiscardForEnergyToDeployType => IDiscardForEnergyToDeployType.Pack(builder, _o.AsIDiscardForEnergyToDeployType()).Value, 
			TGoalActData.IDiscardForEnergyToEvolutionType => IDiscardForEnergyToEvolutionType.Pack(builder, _o.AsIDiscardForEnergyToEvolutionType()).Value, 
			_ => 0, 
		};
	}
}
