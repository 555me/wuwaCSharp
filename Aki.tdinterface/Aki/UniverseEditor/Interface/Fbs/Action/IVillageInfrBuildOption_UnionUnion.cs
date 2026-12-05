using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVillageInfrBuildOption_UnionUnion
{
	public IVillageInfrBuildOption_Union Type { get; set; }

	public object Value { get; set; }

	public IVillageInfrBuildOption_UnionUnion()
	{
		Type = IVillageInfrBuildOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVillageInfrBuildOptionT AsIVillageInfrBuildOption()
	{
		return As<IVillageInfrBuildOptionT>();
	}

	public static IVillageInfrBuildOption_UnionUnion FromIVillageInfrBuildOption(IVillageInfrBuildOptionT _ivillageinfrbuildoption)
	{
		return new IVillageInfrBuildOption_UnionUnion
		{
			Type = IVillageInfrBuildOption_Union.IVillageInfrBuildOption,
			Value = _ivillageinfrbuildoption
		};
	}

	public IVillageInfrVillageLevelT AsIVillageInfrVillageLevel()
	{
		return As<IVillageInfrVillageLevelT>();
	}

	public static IVillageInfrBuildOption_UnionUnion FromIVillageInfrVillageLevel(IVillageInfrVillageLevelT _ivillageinfrvillagelevel)
	{
		return new IVillageInfrBuildOption_UnionUnion
		{
			Type = IVillageInfrBuildOption_Union.IVillageInfrVillageLevel,
			Value = _ivillageinfrvillagelevel
		};
	}

	public IVillageInfrTreeProcessT AsIVillageInfrTreeProcess()
	{
		return As<IVillageInfrTreeProcessT>();
	}

	public static IVillageInfrBuildOption_UnionUnion FromIVillageInfrTreeProcess(IVillageInfrTreeProcessT _ivillageinfrtreeprocess)
	{
		return new IVillageInfrBuildOption_UnionUnion
		{
			Type = IVillageInfrBuildOption_Union.IVillageInfrTreeProcess,
			Value = _ivillageinfrtreeprocess
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVillageInfrBuildOption_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVillageInfrBuildOption_Union.IVillageInfrBuildOption => IVillageInfrBuildOption.Pack(builder, _o.AsIVillageInfrBuildOption()).Value, 
			IVillageInfrBuildOption_Union.IVillageInfrVillageLevel => IVillageInfrVillageLevel.Pack(builder, _o.AsIVillageInfrVillageLevel()).Value, 
			IVillageInfrBuildOption_Union.IVillageInfrTreeProcess => IVillageInfrTreeProcess.Pack(builder, _o.AsIVillageInfrTreeProcess()).Value, 
			_ => 0, 
		};
	}
}
