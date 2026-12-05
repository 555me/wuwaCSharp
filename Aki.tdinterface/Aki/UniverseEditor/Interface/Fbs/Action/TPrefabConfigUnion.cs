using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPrefabConfigUnion
{
	public TPrefabConfig Type { get; set; }

	public object Value { get; set; }

	public TPrefabConfigUnion()
	{
		Type = TPrefabConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPrefabConfigT AsIPrefabConfig()
	{
		return As<IPrefabConfigT>();
	}

	public static TPrefabConfigUnion FromIPrefabConfig(IPrefabConfigT _iprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.IPrefabConfig,
			Value = _iprefabconfig
		};
	}

	public IRandomPrefabConfigT AsIRandomPrefabConfig()
	{
		return As<IRandomPrefabConfigT>();
	}

	public static TPrefabConfigUnion FromIRandomPrefabConfig(IRandomPrefabConfigT _irandomprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.IRandomPrefabConfig,
			Value = _irandomprefabconfig
		};
	}

	public IRoguePrefabConfigT AsIRoguePrefabConfig()
	{
		return As<IRoguePrefabConfigT>();
	}

	public static TPrefabConfigUnion FromIRoguePrefabConfig(IRoguePrefabConfigT _irogueprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.IRoguePrefabConfig,
			Value = _irogueprefabconfig
		};
	}

	public IRoleTowerPrefabConfigT AsIRoleTowerPrefabConfig()
	{
		return As<IRoleTowerPrefabConfigT>();
	}

	public static TPrefabConfigUnion FromIRoleTowerPrefabConfig(IRoleTowerPrefabConfigT _iroletowerprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.IRoleTowerPrefabConfig,
			Value = _iroletowerprefabconfig
		};
	}

	public ISlashTowerPrefabConfigT AsISlashTowerPrefabConfig()
	{
		return As<ISlashTowerPrefabConfigT>();
	}

	public static TPrefabConfigUnion FromISlashTowerPrefabConfig(ISlashTowerPrefabConfigT _islashtowerprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.ISlashTowerPrefabConfig,
			Value = _islashtowerprefabconfig
		};
	}

	public ITowerDungeonPrefabConfigT AsITowerDungeonPrefabConfig()
	{
		return As<ITowerDungeonPrefabConfigT>();
	}

	public static TPrefabConfigUnion FromITowerDungeonPrefabConfig(ITowerDungeonPrefabConfigT _itowerdungeonprefabconfig)
	{
		return new TPrefabConfigUnion
		{
			Type = TPrefabConfig.ITowerDungeonPrefabConfig,
			Value = _itowerdungeonprefabconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPrefabConfigUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPrefabConfig.IPrefabConfig => IPrefabConfig.Pack(builder, _o.AsIPrefabConfig()).Value, 
			TPrefabConfig.IRandomPrefabConfig => IRandomPrefabConfig.Pack(builder, _o.AsIRandomPrefabConfig()).Value, 
			TPrefabConfig.IRoguePrefabConfig => IRoguePrefabConfig.Pack(builder, _o.AsIRoguePrefabConfig()).Value, 
			TPrefabConfig.IRoleTowerPrefabConfig => IRoleTowerPrefabConfig.Pack(builder, _o.AsIRoleTowerPrefabConfig()).Value, 
			TPrefabConfig.ISlashTowerPrefabConfig => ISlashTowerPrefabConfig.Pack(builder, _o.AsISlashTowerPrefabConfig()).Value, 
			TPrefabConfig.ITowerDungeonPrefabConfig => ITowerDungeonPrefabConfig.Pack(builder, _o.AsITowerDungeonPrefabConfig()).Value, 
			_ => 0, 
		};
	}
}
