using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class THookLockScreenDetectTypeUnion
{
	public THookLockScreenDetectType Type { get; set; }

	public object Value { get; set; }

	public THookLockScreenDetectTypeUnion()
	{
		Type = THookLockScreenDetectType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHookLockScreenDetectTypeCentralEllipseT AsIHookLockScreenDetectTypeCentralEllipse()
	{
		return As<IHookLockScreenDetectTypeCentralEllipseT>();
	}

	public static THookLockScreenDetectTypeUnion FromIHookLockScreenDetectTypeCentralEllipse(IHookLockScreenDetectTypeCentralEllipseT _ihooklockscreendetecttypecentralellipse)
	{
		return new THookLockScreenDetectTypeUnion
		{
			Type = THookLockScreenDetectType.IHookLockScreenDetectTypeCentralEllipse,
			Value = _ihooklockscreendetecttypecentralellipse
		};
	}

	public IHookLockScreenDetectTypeFullScreenT AsIHookLockScreenDetectTypeFullScreen()
	{
		return As<IHookLockScreenDetectTypeFullScreenT>();
	}

	public static THookLockScreenDetectTypeUnion FromIHookLockScreenDetectTypeFullScreen(IHookLockScreenDetectTypeFullScreenT _ihooklockscreendetecttypefullscreen)
	{
		return new THookLockScreenDetectTypeUnion
		{
			Type = THookLockScreenDetectType.IHookLockScreenDetectTypeFullScreen,
			Value = _ihooklockscreendetecttypefullscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, THookLockScreenDetectTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THookLockScreenDetectType.IHookLockScreenDetectTypeCentralEllipse => IHookLockScreenDetectTypeCentralEllipse.Pack(builder, _o.AsIHookLockScreenDetectTypeCentralEllipse()).Value, 
			THookLockScreenDetectType.IHookLockScreenDetectTypeFullScreen => IHookLockScreenDetectTypeFullScreen.Pack(builder, _o.AsIHookLockScreenDetectTypeFullScreen()).Value, 
			_ => 0, 
		};
	}
}
