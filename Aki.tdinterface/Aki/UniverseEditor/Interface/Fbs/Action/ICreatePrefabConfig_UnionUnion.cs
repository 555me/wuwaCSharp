using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICreatePrefabConfig_UnionUnion
{
	public ICreatePrefabConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ICreatePrefabConfig_UnionUnion()
	{
		Type = ICreatePrefabConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICreatePrefabConfigT AsICreatePrefabConfig()
	{
		return As<ICreatePrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromICreatePrefabConfig(ICreatePrefabConfigT _icreateprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.ICreatePrefabConfig,
			Value = _icreateprefabconfig
		};
	}

	public IPrefabConfigT AsIPrefabConfig()
	{
		return As<IPrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromIPrefabConfig(IPrefabConfigT _iprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.IPrefabConfig,
			Value = _iprefabconfig
		};
	}

	public IRandomPrefabConfigT AsIRandomPrefabConfig()
	{
		return As<IRandomPrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromIRandomPrefabConfig(IRandomPrefabConfigT _irandomprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.IRandomPrefabConfig,
			Value = _irandomprefabconfig
		};
	}

	public ITowerDungeonPrefabConfigT AsITowerDungeonPrefabConfig()
	{
		return As<ITowerDungeonPrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromITowerDungeonPrefabConfig(ITowerDungeonPrefabConfigT _itowerdungeonprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.ITowerDungeonPrefabConfig,
			Value = _itowerdungeonprefabconfig
		};
	}

	public IRoguePrefabConfigT AsIRoguePrefabConfig()
	{
		return As<IRoguePrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromIRoguePrefabConfig(IRoguePrefabConfigT _irogueprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.IRoguePrefabConfig,
			Value = _irogueprefabconfig
		};
	}

	public ISlashTowerPrefabConfigT AsISlashTowerPrefabConfig()
	{
		return As<ISlashTowerPrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromISlashTowerPrefabConfig(ISlashTowerPrefabConfigT _islashtowerprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.ISlashTowerPrefabConfig,
			Value = _islashtowerprefabconfig
		};
	}

	public IRoleTowerPrefabConfigT AsIRoleTowerPrefabConfig()
	{
		return As<IRoleTowerPrefabConfigT>();
	}

	public static ICreatePrefabConfig_UnionUnion FromIRoleTowerPrefabConfig(IRoleTowerPrefabConfigT _iroletowerprefabconfig)
	{
		return new ICreatePrefabConfig_UnionUnion
		{
			Type = ICreatePrefabConfig_Union.IRoleTowerPrefabConfig,
			Value = _iroletowerprefabconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICreatePrefabConfig_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICreatePrefabConfig_Union.ICreatePrefabConfig => ICreatePrefabConfig.Pack(builder, _o.AsICreatePrefabConfig()).Value, 
			ICreatePrefabConfig_Union.IPrefabConfig => IPrefabConfig.Pack(builder, _o.AsIPrefabConfig()).Value, 
			ICreatePrefabConfig_Union.IRandomPrefabConfig => IRandomPrefabConfig.Pack(builder, _o.AsIRandomPrefabConfig()).Value, 
			ICreatePrefabConfig_Union.ITowerDungeonPrefabConfig => ITowerDungeonPrefabConfig.Pack(builder, _o.AsITowerDungeonPrefabConfig()).Value, 
			ICreatePrefabConfig_Union.IRoguePrefabConfig => IRoguePrefabConfig.Pack(builder, _o.AsIRoguePrefabConfig()).Value, 
			ICreatePrefabConfig_Union.ISlashTowerPrefabConfig => ISlashTowerPrefabConfig.Pack(builder, _o.AsISlashTowerPrefabConfig()).Value, 
			ICreatePrefabConfig_Union.IRoleTowerPrefabConfig => IRoleTowerPrefabConfig.Pack(builder, _o.AsIRoleTowerPrefabConfig()).Value, 
			_ => 0, 
		};
	}
}
