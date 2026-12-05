using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISpecialGamePlayConfig_UnionUnion
{
	public ISpecialGamePlayConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecialGamePlayConfig_UnionUnion()
	{
		Type = ISpecialGamePlayConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecialGamePlayConfigT AsISpecialGamePlayConfig()
	{
		return As<ISpecialGamePlayConfigT>();
	}

	public static ISpecialGamePlayConfig_UnionUnion FromISpecialGamePlayConfig(ISpecialGamePlayConfigT _ispecialgameplayconfig)
	{
		return new ISpecialGamePlayConfig_UnionUnion
		{
			Type = ISpecialGamePlayConfig_Union.ISpecialGamePlayConfig,
			Value = _ispecialgameplayconfig
		};
	}

	public IStalkingGamePlayConfigT AsIStalkingGamePlayConfig()
	{
		return As<IStalkingGamePlayConfigT>();
	}

	public static ISpecialGamePlayConfig_UnionUnion FromIStalkingGamePlayConfig(IStalkingGamePlayConfigT _istalkinggameplayconfig)
	{
		return new ISpecialGamePlayConfig_UnionUnion
		{
			Type = ISpecialGamePlayConfig_Union.IStalkingGamePlayConfig,
			Value = _istalkinggameplayconfig
		};
	}

	public IFreezeOnSightGamePlayConfigT AsIFreezeOnSightGamePlayConfig()
	{
		return As<IFreezeOnSightGamePlayConfigT>();
	}

	public static ISpecialGamePlayConfig_UnionUnion FromIFreezeOnSightGamePlayConfig(IFreezeOnSightGamePlayConfigT _ifreezeonsightgameplayconfig)
	{
		return new ISpecialGamePlayConfig_UnionUnion
		{
			Type = ISpecialGamePlayConfig_Union.IFreezeOnSightGamePlayConfig,
			Value = _ifreezeonsightgameplayconfig
		};
	}

	public IFirstPersonTurretGamePlayConfigT AsIFirstPersonTurretGamePlayConfig()
	{
		return As<IFirstPersonTurretGamePlayConfigT>();
	}

	public static ISpecialGamePlayConfig_UnionUnion FromIFirstPersonTurretGamePlayConfig(IFirstPersonTurretGamePlayConfigT _ifirstpersonturretgameplayconfig)
	{
		return new ISpecialGamePlayConfig_UnionUnion
		{
			Type = ISpecialGamePlayConfig_Union.IFirstPersonTurretGamePlayConfig,
			Value = _ifirstpersonturretgameplayconfig
		};
	}

	public IEavesdropGamePlayConfigT AsIEavesdropGamePlayConfig()
	{
		return As<IEavesdropGamePlayConfigT>();
	}

	public static ISpecialGamePlayConfig_UnionUnion FromIEavesdropGamePlayConfig(IEavesdropGamePlayConfigT _ieavesdropgameplayconfig)
	{
		return new ISpecialGamePlayConfig_UnionUnion
		{
			Type = ISpecialGamePlayConfig_Union.IEavesdropGamePlayConfig,
			Value = _ieavesdropgameplayconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecialGamePlayConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecialGamePlayConfig_Union.ISpecialGamePlayConfig => ISpecialGamePlayConfig.Pack(builder, _o.AsISpecialGamePlayConfig()).Value, 
			ISpecialGamePlayConfig_Union.IStalkingGamePlayConfig => IStalkingGamePlayConfig.Pack(builder, _o.AsIStalkingGamePlayConfig()).Value, 
			ISpecialGamePlayConfig_Union.IFreezeOnSightGamePlayConfig => IFreezeOnSightGamePlayConfig.Pack(builder, _o.AsIFreezeOnSightGamePlayConfig()).Value, 
			ISpecialGamePlayConfig_Union.IFirstPersonTurretGamePlayConfig => IFirstPersonTurretGamePlayConfig.Pack(builder, _o.AsIFirstPersonTurretGamePlayConfig()).Value, 
			ISpecialGamePlayConfig_Union.IEavesdropGamePlayConfig => IEavesdropGamePlayConfig.Pack(builder, _o.AsIEavesdropGamePlayConfig()).Value, 
			_ => 0, 
		};
	}
}
