using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerFocusType_UnionUnion
{
	public IResetPlayerFocusType_Union Type { get; set; }

	public object Value { get; set; }

	public IResetPlayerFocusType_UnionUnion()
	{
		Type = IResetPlayerFocusType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResetPlayerFocusTypeT AsIResetPlayerFocusType()
	{
		return As<IResetPlayerFocusTypeT>();
	}

	public static IResetPlayerFocusType_UnionUnion FromIResetPlayerFocusType(IResetPlayerFocusTypeT _iresetplayerfocustype)
	{
		return new IResetPlayerFocusType_UnionUnion
		{
			Type = IResetPlayerFocusType_Union.IResetPlayerFocusType,
			Value = _iresetplayerfocustype
		};
	}

	public IResetPlayerFocusToDefaultDirectionT AsIResetPlayerFocusToDefaultDirection()
	{
		return As<IResetPlayerFocusToDefaultDirectionT>();
	}

	public static IResetPlayerFocusType_UnionUnion FromIResetPlayerFocusToDefaultDirection(IResetPlayerFocusToDefaultDirectionT _iresetplayerfocustodefaultdirection)
	{
		return new IResetPlayerFocusType_UnionUnion
		{
			Type = IResetPlayerFocusType_Union.IResetPlayerFocusToDefaultDirection,
			Value = _iresetplayerfocustodefaultdirection
		};
	}

	public IResetPlayerFocusToFixedDirectionT AsIResetPlayerFocusToFixedDirection()
	{
		return As<IResetPlayerFocusToFixedDirectionT>();
	}

	public static IResetPlayerFocusType_UnionUnion FromIResetPlayerFocusToFixedDirection(IResetPlayerFocusToFixedDirectionT _iresetplayerfocustofixeddirection)
	{
		return new IResetPlayerFocusType_UnionUnion
		{
			Type = IResetPlayerFocusType_Union.IResetPlayerFocusToFixedDirection,
			Value = _iresetplayerfocustofixeddirection
		};
	}

	public static int Pack(FlatBufferBuilder builder, IResetPlayerFocusType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IResetPlayerFocusType_Union.IResetPlayerFocusType => IResetPlayerFocusType.Pack(builder, _o.AsIResetPlayerFocusType()).Value, 
			IResetPlayerFocusType_Union.IResetPlayerFocusToDefaultDirection => IResetPlayerFocusToDefaultDirection.Pack(builder, _o.AsIResetPlayerFocusToDefaultDirection()).Value, 
			IResetPlayerFocusType_Union.IResetPlayerFocusToFixedDirection => IResetPlayerFocusToFixedDirection.Pack(builder, _o.AsIResetPlayerFocusToFixedDirection()).Value, 
			_ => 0, 
		};
	}
}
