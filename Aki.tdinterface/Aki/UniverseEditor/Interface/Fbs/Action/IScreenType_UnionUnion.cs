using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IScreenType_UnionUnion
{
	public IScreenType_Union Type { get; set; }

	public object Value { get; set; }

	public IScreenType_UnionUnion()
	{
		Type = IScreenType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IScreenTypeT AsIScreenType()
	{
		return As<IScreenTypeT>();
	}

	public static IScreenType_UnionUnion FromIScreenType(IScreenTypeT _iscreentype)
	{
		return new IScreenType_UnionUnion
		{
			Type = IScreenType_Union.IScreenType,
			Value = _iscreentype
		};
	}

	public IMainScreenT AsIMainScreen()
	{
		return As<IMainScreenT>();
	}

	public static IScreenType_UnionUnion FromIMainScreen(IMainScreenT _imainscreen)
	{
		return new IScreenType_UnionUnion
		{
			Type = IScreenType_Union.IMainScreen,
			Value = _imainscreen
		};
	}

	public ISubScreenT AsISubScreen()
	{
		return As<ISubScreenT>();
	}

	public static IScreenType_UnionUnion FromISubScreen(ISubScreenT _isubscreen)
	{
		return new IScreenType_UnionUnion
		{
			Type = IScreenType_Union.ISubScreen,
			Value = _isubscreen
		};
	}

	public static int Pack(FlatBufferBuilder builder, IScreenType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IScreenType_Union.IScreenType => IScreenType.Pack(builder, _o.AsIScreenType()).Value, 
			IScreenType_Union.IMainScreen => IMainScreen.Pack(builder, _o.AsIMainScreen()).Value, 
			IScreenType_Union.ISubScreen => ISubScreen.Pack(builder, _o.AsISubScreen()).Value, 
			_ => 0, 
		};
	}
}
