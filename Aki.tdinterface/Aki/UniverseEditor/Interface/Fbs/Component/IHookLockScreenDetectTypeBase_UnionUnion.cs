using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookLockScreenDetectTypeBase_UnionUnion
{
	public IHookLockScreenDetectTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IHookLockScreenDetectTypeBase_UnionUnion()
	{
		Type = IHookLockScreenDetectTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHookLockScreenDetectTypeBaseT AsIHookLockScreenDetectTypeBase()
	{
		return As<IHookLockScreenDetectTypeBaseT>();
	}

	public static IHookLockScreenDetectTypeBase_UnionUnion FromIHookLockScreenDetectTypeBase(IHookLockScreenDetectTypeBaseT _ihooklockscreendetecttypebase)
	{
		return new IHookLockScreenDetectTypeBase_UnionUnion
		{
			Type = IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeBase,
			Value = _ihooklockscreendetecttypebase
		};
	}

	public IHookLockScreenDetectTypeCentralEllipseT AsIHookLockScreenDetectTypeCentralEllipse()
	{
		return As<IHookLockScreenDetectTypeCentralEllipseT>();
	}

	public static IHookLockScreenDetectTypeBase_UnionUnion FromIHookLockScreenDetectTypeCentralEllipse(IHookLockScreenDetectTypeCentralEllipseT _ihooklockscreendetecttypecentralellipse)
	{
		return new IHookLockScreenDetectTypeBase_UnionUnion
		{
			Type = IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeCentralEllipse,
			Value = _ihooklockscreendetecttypecentralellipse
		};
	}

	public IHookLockScreenDetectTypeFullScreenT AsIHookLockScreenDetectTypeFullScreen()
	{
		return As<IHookLockScreenDetectTypeFullScreenT>();
	}

	public static IHookLockScreenDetectTypeBase_UnionUnion FromIHookLockScreenDetectTypeFullScreen(IHookLockScreenDetectTypeFullScreenT _ihooklockscreendetecttypefullscreen)
	{
		return new IHookLockScreenDetectTypeBase_UnionUnion
		{
			Type = IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeFullScreen,
			Value = _ihooklockscreendetecttypefullscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHookLockScreenDetectTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeBase => IHookLockScreenDetectTypeBase.Pack(builder, _o.AsIHookLockScreenDetectTypeBase()).Value, 
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeCentralEllipse => IHookLockScreenDetectTypeCentralEllipse.Pack(builder, _o.AsIHookLockScreenDetectTypeCentralEllipse()).Value, 
			IHookLockScreenDetectTypeBase_Union.IHookLockScreenDetectTypeFullScreen => IHookLockScreenDetectTypeFullScreen.Pack(builder, _o.AsIHookLockScreenDetectTypeFullScreen()).Value, 
			_ => 0, 
		};
	}
}
