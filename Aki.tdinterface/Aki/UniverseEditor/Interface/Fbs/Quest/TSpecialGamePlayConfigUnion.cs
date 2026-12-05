using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TSpecialGamePlayConfigUnion
{
	public TSpecialGamePlayConfig Type { get; set; }

	public object Value { get; set; }

	public TSpecialGamePlayConfigUnion()
	{
		Type = TSpecialGamePlayConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEavesdropGamePlayConfigT AsIEavesdropGamePlayConfig()
	{
		return As<IEavesdropGamePlayConfigT>();
	}

	public static TSpecialGamePlayConfigUnion FromIEavesdropGamePlayConfig(IEavesdropGamePlayConfigT _ieavesdropgameplayconfig)
	{
		return new TSpecialGamePlayConfigUnion
		{
			Type = TSpecialGamePlayConfig.IEavesdropGamePlayConfig,
			Value = _ieavesdropgameplayconfig
		};
	}

	public IFirstPersonTurretGamePlayConfigT AsIFirstPersonTurretGamePlayConfig()
	{
		return As<IFirstPersonTurretGamePlayConfigT>();
	}

	public static TSpecialGamePlayConfigUnion FromIFirstPersonTurretGamePlayConfig(IFirstPersonTurretGamePlayConfigT _ifirstpersonturretgameplayconfig)
	{
		return new TSpecialGamePlayConfigUnion
		{
			Type = TSpecialGamePlayConfig.IFirstPersonTurretGamePlayConfig,
			Value = _ifirstpersonturretgameplayconfig
		};
	}

	public IFreezeOnSightGamePlayConfigT AsIFreezeOnSightGamePlayConfig()
	{
		return As<IFreezeOnSightGamePlayConfigT>();
	}

	public static TSpecialGamePlayConfigUnion FromIFreezeOnSightGamePlayConfig(IFreezeOnSightGamePlayConfigT _ifreezeonsightgameplayconfig)
	{
		return new TSpecialGamePlayConfigUnion
		{
			Type = TSpecialGamePlayConfig.IFreezeOnSightGamePlayConfig,
			Value = _ifreezeonsightgameplayconfig
		};
	}

	public IStalkingGamePlayConfigT AsIStalkingGamePlayConfig()
	{
		return As<IStalkingGamePlayConfigT>();
	}

	public static TSpecialGamePlayConfigUnion FromIStalkingGamePlayConfig(IStalkingGamePlayConfigT _istalkinggameplayconfig)
	{
		return new TSpecialGamePlayConfigUnion
		{
			Type = TSpecialGamePlayConfig.IStalkingGamePlayConfig,
			Value = _istalkinggameplayconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSpecialGamePlayConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSpecialGamePlayConfig.IEavesdropGamePlayConfig => IEavesdropGamePlayConfig.Pack(builder, _o.AsIEavesdropGamePlayConfig()).Value, 
			TSpecialGamePlayConfig.IFirstPersonTurretGamePlayConfig => IFirstPersonTurretGamePlayConfig.Pack(builder, _o.AsIFirstPersonTurretGamePlayConfig()).Value, 
			TSpecialGamePlayConfig.IFreezeOnSightGamePlayConfig => IFreezeOnSightGamePlayConfig.Pack(builder, _o.AsIFreezeOnSightGamePlayConfig()).Value, 
			TSpecialGamePlayConfig.IStalkingGamePlayConfig => IStalkingGamePlayConfig.Pack(builder, _o.AsIStalkingGamePlayConfig()).Value, 
			_ => 0, 
		};
	}
}
