using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TScreenUnion
{
	public TScreen Type { get; set; }

	public object Value { get; set; }

	public TScreenUnion()
	{
		Type = TScreen.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMainScreenT AsIMainScreen()
	{
		return As<IMainScreenT>();
	}

	public static TScreenUnion FromIMainScreen(IMainScreenT _imainscreen)
	{
		return new TScreenUnion
		{
			Type = TScreen.IMainScreen,
			Value = _imainscreen
		};
	}

	public ISubScreenT AsISubScreen()
	{
		return As<ISubScreenT>();
	}

	public static TScreenUnion FromISubScreen(ISubScreenT _isubscreen)
	{
		return new TScreenUnion
		{
			Type = TScreen.ISubScreen,
			Value = _isubscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, TScreenUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TScreen.IMainScreen => IMainScreen.Pack(builder, _o.AsIMainScreen()).Value, 
			TScreen.ISubScreen => ISubScreen.Pack(builder, _o.AsISubScreen()).Value, 
			_ => 0, 
		};
	}
}
