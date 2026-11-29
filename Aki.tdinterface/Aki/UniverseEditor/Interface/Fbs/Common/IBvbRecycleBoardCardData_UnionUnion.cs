using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbRecycleBoardCardData_UnionUnion
{
	public IBvbRecycleBoardCardData_Union Type { get; set; }

	public object Value { get; set; }

	public IBvbRecycleBoardCardData_UnionUnion()
	{
		Type = IBvbRecycleBoardCardData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbRecycleBoardCardDataT AsIBvbRecycleBoardCardData()
	{
		return As<IBvbRecycleBoardCardDataT>();
	}

	public static IBvbRecycleBoardCardData_UnionUnion FromIBvbRecycleBoardCardData(IBvbRecycleBoardCardDataT _ibvbrecycleboardcarddata)
	{
		return new IBvbRecycleBoardCardData_UnionUnion
		{
			Type = IBvbRecycleBoardCardData_Union.IBvbRecycleBoardCardData,
			Value = _ibvbrecycleboardcarddata
		};
	}

	public IDiscardForEnergyToDeployTypeT AsIDiscardForEnergyToDeployType()
	{
		return As<IDiscardForEnergyToDeployTypeT>();
	}

	public static IBvbRecycleBoardCardData_UnionUnion FromIDiscardForEnergyToDeployType(IDiscardForEnergyToDeployTypeT _idiscardforenergytodeploytype)
	{
		return new IBvbRecycleBoardCardData_UnionUnion
		{
			Type = IBvbRecycleBoardCardData_Union.IDiscardForEnergyToDeployType,
			Value = _idiscardforenergytodeploytype
		};
	}

	public IDiscardForEnergyToEvolutionTypeT AsIDiscardForEnergyToEvolutionType()
	{
		return As<IDiscardForEnergyToEvolutionTypeT>();
	}

	public static IBvbRecycleBoardCardData_UnionUnion FromIDiscardForEnergyToEvolutionType(IDiscardForEnergyToEvolutionTypeT _idiscardforenergytoevolutiontype)
	{
		return new IBvbRecycleBoardCardData_UnionUnion
		{
			Type = IBvbRecycleBoardCardData_Union.IDiscardForEnergyToEvolutionType,
			Value = _idiscardforenergytoevolutiontype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBvbRecycleBoardCardData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBvbRecycleBoardCardData_Union.IBvbRecycleBoardCardData => IBvbRecycleBoardCardData.Pack(builder, _o.AsIBvbRecycleBoardCardData()).Value, 
			IBvbRecycleBoardCardData_Union.IDiscardForEnergyToDeployType => IDiscardForEnergyToDeployType.Pack(builder, _o.AsIDiscardForEnergyToDeployType()).Value, 
			IBvbRecycleBoardCardData_Union.IDiscardForEnergyToEvolutionType => IDiscardForEnergyToEvolutionType.Pack(builder, _o.AsIDiscardForEnergyToEvolutionType()).Value, 
			_ => 0, 
		};
	}
}
