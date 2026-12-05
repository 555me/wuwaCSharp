using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVillageInfrBuildTypeUnion
{
	public TVillageInfrBuildType Type { get; set; }

	public object Value { get; set; }

	public TVillageInfrBuildTypeUnion()
	{
		Type = TVillageInfrBuildType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVillageInfrTreeProcessT AsIVillageInfrTreeProcess()
	{
		return As<IVillageInfrTreeProcessT>();
	}

	public static TVillageInfrBuildTypeUnion FromIVillageInfrTreeProcess(IVillageInfrTreeProcessT _ivillageinfrtreeprocess)
	{
		return new TVillageInfrBuildTypeUnion
		{
			Type = TVillageInfrBuildType.IVillageInfrTreeProcess,
			Value = _ivillageinfrtreeprocess
		};
	}

	public IVillageInfrVillageLevelT AsIVillageInfrVillageLevel()
	{
		return As<IVillageInfrVillageLevelT>();
	}

	public static TVillageInfrBuildTypeUnion FromIVillageInfrVillageLevel(IVillageInfrVillageLevelT _ivillageinfrvillagelevel)
	{
		return new TVillageInfrBuildTypeUnion
		{
			Type = TVillageInfrBuildType.IVillageInfrVillageLevel,
			Value = _ivillageinfrvillagelevel
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVillageInfrBuildTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVillageInfrBuildType.IVillageInfrTreeProcess => IVillageInfrTreeProcess.Pack(builder, _o.AsIVillageInfrTreeProcess()).Value, 
			TVillageInfrBuildType.IVillageInfrVillageLevel => IVillageInfrVillageLevel.Pack(builder, _o.AsIVillageInfrVillageLevel()).Value, 
			_ => 0, 
		};
	}
}
