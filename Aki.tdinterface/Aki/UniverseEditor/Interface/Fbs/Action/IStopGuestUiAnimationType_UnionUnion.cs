using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopGuestUiAnimationType_UnionUnion
{
	public IStopGuestUiAnimationType_Union Type { get; set; }

	public object Value { get; set; }

	public IStopGuestUiAnimationType_UnionUnion()
	{
		Type = IStopGuestUiAnimationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStopGuestUiAnimationTypeT AsIStopGuestUiAnimationType()
	{
		return As<IStopGuestUiAnimationTypeT>();
	}

	public static IStopGuestUiAnimationType_UnionUnion FromIStopGuestUiAnimationType(IStopGuestUiAnimationTypeT _istopguestuianimationtype)
	{
		return new IStopGuestUiAnimationType_UnionUnion
		{
			Type = IStopGuestUiAnimationType_Union.IStopGuestUiAnimationType,
			Value = _istopguestuianimationtype
		};
	}

	public IStopGuestCartethyiaT AsIStopGuestCartethyia()
	{
		return As<IStopGuestCartethyiaT>();
	}

	public static IStopGuestUiAnimationType_UnionUnion FromIStopGuestCartethyia(IStopGuestCartethyiaT _istopguestcartethyia)
	{
		return new IStopGuestUiAnimationType_UnionUnion
		{
			Type = IStopGuestUiAnimationType_Union.IStopGuestCartethyia,
			Value = _istopguestcartethyia
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStopGuestUiAnimationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStopGuestUiAnimationType_Union.IStopGuestUiAnimationType => IStopGuestUiAnimationType.Pack(builder, _o.AsIStopGuestUiAnimationType()).Value, 
			IStopGuestUiAnimationType_Union.IStopGuestCartethyia => IStopGuestCartethyia.Pack(builder, _o.AsIStopGuestCartethyia()).Value, 
			_ => 0, 
		};
	}
}
