using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoEntityBase_UnionUnion
{
	public IWuWaGoEntityBase_Union Type { get; set; }

	public object Value { get; set; }

	public IWuWaGoEntityBase_UnionUnion()
	{
		Type = IWuWaGoEntityBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWuWaGoEntityBaseT AsIWuWaGoEntityBase()
	{
		return As<IWuWaGoEntityBaseT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoEntityBase(IWuWaGoEntityBaseT _iwuwagoentitybase)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoEntityBase,
			Value = _iwuwagoentitybase
		};
	}

	public IWuWaGoLevelCenterT AsIWuWaGoLevelCenter()
	{
		return As<IWuWaGoLevelCenterT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoLevelCenter(IWuWaGoLevelCenterT _iwuwagolevelcenter)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoLevelCenter,
			Value = _iwuwagolevelcenter
		};
	}

	public IWuWaGoMovableFloorT AsIWuWaGoMovableFloor()
	{
		return As<IWuWaGoMovableFloorT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoMovableFloor(IWuWaGoMovableFloorT _iwuwagomovablefloor)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoMovableFloor,
			Value = _iwuwagomovablefloor
		};
	}

	public IWuWaGoPullRodT AsIWuWaGoPullRod()
	{
		return As<IWuWaGoPullRodT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoPullRod(IWuWaGoPullRodT _iwuwagopullrod)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoPullRod,
			Value = _iwuwagopullrod
		};
	}

	public IWuWaGoPressureTriggerT AsIWuWaGoPressureTrigger()
	{
		return As<IWuWaGoPressureTriggerT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoPressureTrigger(IWuWaGoPressureTriggerT _iwuwagopressuretrigger)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoPressureTrigger,
			Value = _iwuwagopressuretrigger
		};
	}

	public IWuWaGoGearT AsIWuWaGoGear()
	{
		return As<IWuWaGoGearT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoGear(IWuWaGoGearT _iwuwagogear)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoGear,
			Value = _iwuwagogear
		};
	}

	public IWuWaGoSpikeTrapT AsIWuWaGoSpikeTrap()
	{
		return As<IWuWaGoSpikeTrapT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoSpikeTrap(IWuWaGoSpikeTrapT _iwuwagospiketrap)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoSpikeTrap,
			Value = _iwuwagospiketrap
		};
	}

	public IWuWaGoBowTrapT AsIWuWaGoBowTrap()
	{
		return As<IWuWaGoBowTrapT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoBowTrap(IWuWaGoBowTrapT _iwuwagobowtrap)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoBowTrap,
			Value = _iwuwagobowtrap
		};
	}

	public IWuWaGoSaveGridT AsIWuWaGoSaveGrid()
	{
		return As<IWuWaGoSaveGridT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoSaveGrid(IWuWaGoSaveGridT _iwuwagosavegrid)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoSaveGrid,
			Value = _iwuwagosavegrid
		};
	}

	public IWuWaGoEndGridT AsIWuWaGoEndGrid()
	{
		return As<IWuWaGoEndGridT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoEndGrid(IWuWaGoEndGridT _iwuwagoendgrid)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoEndGrid,
			Value = _iwuwagoendgrid
		};
	}

	public IWuWaGoStartGridT AsIWuWaGoStartGrid()
	{
		return As<IWuWaGoStartGridT>();
	}

	public static IWuWaGoEntityBase_UnionUnion FromIWuWaGoStartGrid(IWuWaGoStartGridT _iwuwagostartgrid)
	{
		return new IWuWaGoEntityBase_UnionUnion
		{
			Type = IWuWaGoEntityBase_Union.IWuWaGoStartGrid,
			Value = _iwuwagostartgrid
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWuWaGoEntityBase_UnionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWuWaGoEntityBase_Union.IWuWaGoEntityBase => IWuWaGoEntityBase.Pack(builder, _o.AsIWuWaGoEntityBase()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoLevelCenter => IWuWaGoLevelCenter.Pack(builder, _o.AsIWuWaGoLevelCenter()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoMovableFloor => IWuWaGoMovableFloor.Pack(builder, _o.AsIWuWaGoMovableFloor()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoPullRod => IWuWaGoPullRod.Pack(builder, _o.AsIWuWaGoPullRod()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoPressureTrigger => IWuWaGoPressureTrigger.Pack(builder, _o.AsIWuWaGoPressureTrigger()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoGear => IWuWaGoGear.Pack(builder, _o.AsIWuWaGoGear()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoSpikeTrap => IWuWaGoSpikeTrap.Pack(builder, _o.AsIWuWaGoSpikeTrap()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoBowTrap => IWuWaGoBowTrap.Pack(builder, _o.AsIWuWaGoBowTrap()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoSaveGrid => IWuWaGoSaveGrid.Pack(builder, _o.AsIWuWaGoSaveGrid()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoEndGrid => IWuWaGoEndGrid.Pack(builder, _o.AsIWuWaGoEndGrid()).Value, 
			IWuWaGoEntityBase_Union.IWuWaGoStartGrid => IWuWaGoStartGrid.Pack(builder, _o.AsIWuWaGoStartGrid()).Value, 
			_ => 0, 
		};
	}
}
