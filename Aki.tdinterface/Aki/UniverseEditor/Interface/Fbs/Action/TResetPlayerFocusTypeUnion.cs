using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TResetPlayerFocusTypeUnion
{
	public TResetPlayerFocusType Type { get; set; }

	public object Value { get; set; }

	public TResetPlayerFocusTypeUnion()
	{
		Type = TResetPlayerFocusType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResetPlayerFocusToDefaultDirectionT AsIResetPlayerFocusToDefaultDirection()
	{
		return As<IResetPlayerFocusToDefaultDirectionT>();
	}

	public static TResetPlayerFocusTypeUnion FromIResetPlayerFocusToDefaultDirection(IResetPlayerFocusToDefaultDirectionT _iresetplayerfocustodefaultdirection)
	{
		return new TResetPlayerFocusTypeUnion
		{
			Type = TResetPlayerFocusType.IResetPlayerFocusToDefaultDirection,
			Value = _iresetplayerfocustodefaultdirection
		};
	}

	public IResetPlayerFocusToFixedDirectionT AsIResetPlayerFocusToFixedDirection()
	{
		return As<IResetPlayerFocusToFixedDirectionT>();
	}

	public static TResetPlayerFocusTypeUnion FromIResetPlayerFocusToFixedDirection(IResetPlayerFocusToFixedDirectionT _iresetplayerfocustofixeddirection)
	{
		return new TResetPlayerFocusTypeUnion
		{
			Type = TResetPlayerFocusType.IResetPlayerFocusToFixedDirection,
			Value = _iresetplayerfocustofixeddirection
		};
	}

	public static int Pack(FlatBufferBuilder builder, TResetPlayerFocusTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TResetPlayerFocusType.IResetPlayerFocusToDefaultDirection => IResetPlayerFocusToDefaultDirection.Pack(builder, _o.AsIResetPlayerFocusToDefaultDirection()).Value, 
			TResetPlayerFocusType.IResetPlayerFocusToFixedDirection => IResetPlayerFocusToFixedDirection.Pack(builder, _o.AsIResetPlayerFocusToFixedDirection()).Value, 
			_ => 0, 
		};
	}
}
