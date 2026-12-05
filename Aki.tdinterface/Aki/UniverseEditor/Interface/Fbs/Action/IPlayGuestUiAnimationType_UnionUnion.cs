using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayGuestUiAnimationType_UnionUnion
{
	public IPlayGuestUiAnimationType_Union Type { get; set; }

	public object Value { get; set; }

	public IPlayGuestUiAnimationType_UnionUnion()
	{
		Type = IPlayGuestUiAnimationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayGuestUiAnimationTypeT AsIPlayGuestUiAnimationType()
	{
		return As<IPlayGuestUiAnimationTypeT>();
	}

	public static IPlayGuestUiAnimationType_UnionUnion FromIPlayGuestUiAnimationType(IPlayGuestUiAnimationTypeT _iplayguestuianimationtype)
	{
		return new IPlayGuestUiAnimationType_UnionUnion
		{
			Type = IPlayGuestUiAnimationType_Union.IPlayGuestUiAnimationType,
			Value = _iplayguestuianimationtype
		};
	}

	public IPlayGuestCartethyiaT AsIPlayGuestCartethyia()
	{
		return As<IPlayGuestCartethyiaT>();
	}

	public static IPlayGuestUiAnimationType_UnionUnion FromIPlayGuestCartethyia(IPlayGuestCartethyiaT _iplayguestcartethyia)
	{
		return new IPlayGuestUiAnimationType_UnionUnion
		{
			Type = IPlayGuestUiAnimationType_Union.IPlayGuestCartethyia,
			Value = _iplayguestcartethyia
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPlayGuestUiAnimationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPlayGuestUiAnimationType_Union.IPlayGuestUiAnimationType => IPlayGuestUiAnimationType.Pack(builder, _o.AsIPlayGuestUiAnimationType()).Value, 
			IPlayGuestUiAnimationType_Union.IPlayGuestCartethyia => IPlayGuestCartethyia.Pack(builder, _o.AsIPlayGuestCartethyia()).Value, 
			_ => 0, 
		};
	}
}
