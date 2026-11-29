using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TWuWaGoEntityDataUnion
{
	public TWuWaGoEntityData Type { get; set; }

	public object Value { get; set; }

	public TWuWaGoEntityDataUnion()
	{
		Type = TWuWaGoEntityData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWuWaGoBowTrapT AsIWuWaGoBowTrap()
	{
		return As<IWuWaGoBowTrapT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoBowTrap(IWuWaGoBowTrapT _iwuwagobowtrap)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoBowTrap,
			Value = _iwuwagobowtrap
		};
	}

	public IWuWaGoEndGridT AsIWuWaGoEndGrid()
	{
		return As<IWuWaGoEndGridT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoEndGrid(IWuWaGoEndGridT _iwuwagoendgrid)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoEndGrid,
			Value = _iwuwagoendgrid
		};
	}

	public IWuWaGoGearT AsIWuWaGoGear()
	{
		return As<IWuWaGoGearT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoGear(IWuWaGoGearT _iwuwagogear)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoGear,
			Value = _iwuwagogear
		};
	}

	public IWuWaGoLevelCenterT AsIWuWaGoLevelCenter()
	{
		return As<IWuWaGoLevelCenterT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoLevelCenter(IWuWaGoLevelCenterT _iwuwagolevelcenter)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoLevelCenter,
			Value = _iwuwagolevelcenter
		};
	}

	public IWuWaGoMovableFloorT AsIWuWaGoMovableFloor()
	{
		return As<IWuWaGoMovableFloorT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoMovableFloor(IWuWaGoMovableFloorT _iwuwagomovablefloor)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoMovableFloor,
			Value = _iwuwagomovablefloor
		};
	}

	public IWuWaGoPressureTriggerT AsIWuWaGoPressureTrigger()
	{
		return As<IWuWaGoPressureTriggerT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoPressureTrigger(IWuWaGoPressureTriggerT _iwuwagopressuretrigger)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoPressureTrigger,
			Value = _iwuwagopressuretrigger
		};
	}

	public IWuWaGoPullRodT AsIWuWaGoPullRod()
	{
		return As<IWuWaGoPullRodT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoPullRod(IWuWaGoPullRodT _iwuwagopullrod)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoPullRod,
			Value = _iwuwagopullrod
		};
	}

	public IWuWaGoSaveGridT AsIWuWaGoSaveGrid()
	{
		return As<IWuWaGoSaveGridT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoSaveGrid(IWuWaGoSaveGridT _iwuwagosavegrid)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoSaveGrid,
			Value = _iwuwagosavegrid
		};
	}

	public IWuWaGoSpikeTrapT AsIWuWaGoSpikeTrap()
	{
		return As<IWuWaGoSpikeTrapT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoSpikeTrap(IWuWaGoSpikeTrapT _iwuwagospiketrap)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoSpikeTrap,
			Value = _iwuwagospiketrap
		};
	}

	public IWuWaGoStartGridT AsIWuWaGoStartGrid()
	{
		return As<IWuWaGoStartGridT>();
	}

	public static TWuWaGoEntityDataUnion FromIWuWaGoStartGrid(IWuWaGoStartGridT _iwuwagostartgrid)
	{
		return new TWuWaGoEntityDataUnion
		{
			Type = TWuWaGoEntityData.IWuWaGoStartGrid,
			Value = _iwuwagostartgrid
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWuWaGoEntityDataUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWuWaGoEntityData.IWuWaGoBowTrap => IWuWaGoBowTrap.Pack(builder, _o.AsIWuWaGoBowTrap()).Value, 
			TWuWaGoEntityData.IWuWaGoEndGrid => IWuWaGoEndGrid.Pack(builder, _o.AsIWuWaGoEndGrid()).Value, 
			TWuWaGoEntityData.IWuWaGoGear => IWuWaGoGear.Pack(builder, _o.AsIWuWaGoGear()).Value, 
			TWuWaGoEntityData.IWuWaGoLevelCenter => IWuWaGoLevelCenter.Pack(builder, _o.AsIWuWaGoLevelCenter()).Value, 
			TWuWaGoEntityData.IWuWaGoMovableFloor => IWuWaGoMovableFloor.Pack(builder, _o.AsIWuWaGoMovableFloor()).Value, 
			TWuWaGoEntityData.IWuWaGoPressureTrigger => IWuWaGoPressureTrigger.Pack(builder, _o.AsIWuWaGoPressureTrigger()).Value, 
			TWuWaGoEntityData.IWuWaGoPullRod => IWuWaGoPullRod.Pack(builder, _o.AsIWuWaGoPullRod()).Value, 
			TWuWaGoEntityData.IWuWaGoSaveGrid => IWuWaGoSaveGrid.Pack(builder, _o.AsIWuWaGoSaveGrid()).Value, 
			TWuWaGoEntityData.IWuWaGoSpikeTrap => IWuWaGoSpikeTrap.Pack(builder, _o.AsIWuWaGoSpikeTrap()).Value, 
			TWuWaGoEntityData.IWuWaGoStartGrid => IWuWaGoStartGrid.Pack(builder, _o.AsIWuWaGoStartGrid()).Value, 
			_ => 0, 
		};
	}
}
