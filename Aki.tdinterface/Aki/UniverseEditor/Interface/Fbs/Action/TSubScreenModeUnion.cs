using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSubScreenModeUnion
{
	public TSubScreenMode Type { get; set; }

	public object Value { get; set; }

	public TSubScreenModeUnion()
	{
		Type = TSubScreenMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubScreenModeAdjustT AsISubScreenModeAdjust()
	{
		return As<ISubScreenModeAdjustT>();
	}

	public static TSubScreenModeUnion FromISubScreenModeAdjust(ISubScreenModeAdjustT _isubscreenmodeadjust)
	{
		return new TSubScreenModeUnion
		{
			Type = TSubScreenMode.ISubScreenModeAdjust,
			Value = _isubscreenmodeadjust
		};
	}

	public ISubScreenModeExitT AsISubScreenModeExit()
	{
		return As<ISubScreenModeExitT>();
	}

	public static TSubScreenModeUnion FromISubScreenModeExit(ISubScreenModeExitT _isubscreenmodeexit)
	{
		return new TSubScreenModeUnion
		{
			Type = TSubScreenMode.ISubScreenModeExit,
			Value = _isubscreenmodeexit
		};
	}

	public ISubScreenModeInitT AsISubScreenModeInit()
	{
		return As<ISubScreenModeInitT>();
	}

	public static TSubScreenModeUnion FromISubScreenModeInit(ISubScreenModeInitT _isubscreenmodeinit)
	{
		return new TSubScreenModeUnion
		{
			Type = TSubScreenMode.ISubScreenModeInit,
			Value = _isubscreenmodeinit
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSubScreenModeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSubScreenMode.ISubScreenModeAdjust => ISubScreenModeAdjust.Pack(builder, _o.AsISubScreenModeAdjust()).Value, 
			TSubScreenMode.ISubScreenModeExit => ISubScreenModeExit.Pack(builder, _o.AsISubScreenModeExit()).Value, 
			TSubScreenMode.ISubScreenModeInit => ISubScreenModeInit.Pack(builder, _o.AsISubScreenModeInit()).Value, 
			_ => 0, 
		};
	}
}
