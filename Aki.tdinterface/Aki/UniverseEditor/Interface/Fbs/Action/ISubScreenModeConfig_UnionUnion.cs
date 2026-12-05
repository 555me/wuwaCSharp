using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenModeConfig_UnionUnion
{
	public ISubScreenModeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISubScreenModeConfig_UnionUnion()
	{
		Type = ISubScreenModeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubScreenModeConfigT AsISubScreenModeConfig()
	{
		return As<ISubScreenModeConfigT>();
	}

	public static ISubScreenModeConfig_UnionUnion FromISubScreenModeConfig(ISubScreenModeConfigT _isubscreenmodeconfig)
	{
		return new ISubScreenModeConfig_UnionUnion
		{
			Type = ISubScreenModeConfig_Union.ISubScreenModeConfig,
			Value = _isubscreenmodeconfig
		};
	}

	public ISubScreenModeInitT AsISubScreenModeInit()
	{
		return As<ISubScreenModeInitT>();
	}

	public static ISubScreenModeConfig_UnionUnion FromISubScreenModeInit(ISubScreenModeInitT _isubscreenmodeinit)
	{
		return new ISubScreenModeConfig_UnionUnion
		{
			Type = ISubScreenModeConfig_Union.ISubScreenModeInit,
			Value = _isubscreenmodeinit
		};
	}

	public ISubScreenModeAdjustT AsISubScreenModeAdjust()
	{
		return As<ISubScreenModeAdjustT>();
	}

	public static ISubScreenModeConfig_UnionUnion FromISubScreenModeAdjust(ISubScreenModeAdjustT _isubscreenmodeadjust)
	{
		return new ISubScreenModeConfig_UnionUnion
		{
			Type = ISubScreenModeConfig_Union.ISubScreenModeAdjust,
			Value = _isubscreenmodeadjust
		};
	}

	public ISubScreenModeExitT AsISubScreenModeExit()
	{
		return As<ISubScreenModeExitT>();
	}

	public static ISubScreenModeConfig_UnionUnion FromISubScreenModeExit(ISubScreenModeExitT _isubscreenmodeexit)
	{
		return new ISubScreenModeConfig_UnionUnion
		{
			Type = ISubScreenModeConfig_Union.ISubScreenModeExit,
			Value = _isubscreenmodeexit
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISubScreenModeConfig_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISubScreenModeConfig_Union.ISubScreenModeConfig => ISubScreenModeConfig.Pack(builder, _o.AsISubScreenModeConfig()).Value, 
			ISubScreenModeConfig_Union.ISubScreenModeInit => ISubScreenModeInit.Pack(builder, _o.AsISubScreenModeInit()).Value, 
			ISubScreenModeConfig_Union.ISubScreenModeAdjust => ISubScreenModeAdjust.Pack(builder, _o.AsISubScreenModeAdjust()).Value, 
			ISubScreenModeConfig_Union.ISubScreenModeExit => ISubScreenModeExit.Pack(builder, _o.AsISubScreenModeExit()).Value, 
			_ => 0, 
		};
	}
}
