using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorAutoEjectConfigBase_UnionUnion
{
	public IMotorAutoEjectConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorAutoEjectConfigBase_UnionUnion()
	{
		Type = IMotorAutoEjectConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorAutoEjectConfigBaseT AsIMotorAutoEjectConfigBase()
	{
		return As<IMotorAutoEjectConfigBaseT>();
	}

	public static IMotorAutoEjectConfigBase_UnionUnion FromIMotorAutoEjectConfigBase(IMotorAutoEjectConfigBaseT _imotorautoejectconfigbase)
	{
		return new IMotorAutoEjectConfigBase_UnionUnion
		{
			Type = IMotorAutoEjectConfigBase_Union.IMotorAutoEjectConfigBase,
			Value = _imotorautoejectconfigbase
		};
	}

	public IMotorAutoEjectNextHookConfigT AsIMotorAutoEjectNextHookConfig()
	{
		return As<IMotorAutoEjectNextHookConfigT>();
	}

	public static IMotorAutoEjectConfigBase_UnionUnion FromIMotorAutoEjectNextHookConfig(IMotorAutoEjectNextHookConfigT _imotorautoejectnexthookconfig)
	{
		return new IMotorAutoEjectConfigBase_UnionUnion
		{
			Type = IMotorAutoEjectConfigBase_Union.IMotorAutoEjectNextHookConfig,
			Value = _imotorautoejectnexthookconfig
		};
	}

	public IMotorAutoEjectPositionEntityConfigT AsIMotorAutoEjectPositionEntityConfig()
	{
		return As<IMotorAutoEjectPositionEntityConfigT>();
	}

	public static IMotorAutoEjectConfigBase_UnionUnion FromIMotorAutoEjectPositionEntityConfig(IMotorAutoEjectPositionEntityConfigT _imotorautoejectpositionentityconfig)
	{
		return new IMotorAutoEjectConfigBase_UnionUnion
		{
			Type = IMotorAutoEjectConfigBase_Union.IMotorAutoEjectPositionEntityConfig,
			Value = _imotorautoejectpositionentityconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorAutoEjectConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectConfigBase => IMotorAutoEjectConfigBase.Pack(builder, _o.AsIMotorAutoEjectConfigBase()).Value, 
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectNextHookConfig => IMotorAutoEjectNextHookConfig.Pack(builder, _o.AsIMotorAutoEjectNextHookConfig()).Value, 
			IMotorAutoEjectConfigBase_Union.IMotorAutoEjectPositionEntityConfig => IMotorAutoEjectPositionEntityConfig.Pack(builder, _o.AsIMotorAutoEjectPositionEntityConfig()).Value, 
			_ => 0, 
		};
	}
}
