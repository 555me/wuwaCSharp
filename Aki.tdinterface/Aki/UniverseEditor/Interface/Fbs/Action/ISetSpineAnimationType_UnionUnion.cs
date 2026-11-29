using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSpineAnimationType_UnionUnion
{
	public ISetSpineAnimationType_Union Type { get; set; }

	public object Value { get; set; }

	public ISetSpineAnimationType_UnionUnion()
	{
		Type = ISetSpineAnimationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISetSpineAnimationTypeT AsISetSpineAnimationType()
	{
		return As<ISetSpineAnimationTypeT>();
	}

	public static ISetSpineAnimationType_UnionUnion FromISetSpineAnimationType(ISetSpineAnimationTypeT _isetspineanimationtype)
	{
		return new ISetSpineAnimationType_UnionUnion
		{
			Type = ISetSpineAnimationType_Union.ISetSpineAnimationType,
			Value = _isetspineanimationtype
		};
	}

	public IPlaySpineAnimationT AsIPlaySpineAnimation()
	{
		return As<IPlaySpineAnimationT>();
	}

	public static ISetSpineAnimationType_UnionUnion FromIPlaySpineAnimation(IPlaySpineAnimationT _iplayspineanimation)
	{
		return new ISetSpineAnimationType_UnionUnion
		{
			Type = ISetSpineAnimationType_Union.IPlaySpineAnimation,
			Value = _iplayspineanimation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISetSpineAnimationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISetSpineAnimationType_Union.ISetSpineAnimationType => ISetSpineAnimationType.Pack(builder, _o.AsISetSpineAnimationType()).Value, 
			ISetSpineAnimationType_Union.IPlaySpineAnimation => IPlaySpineAnimation.Pack(builder, _o.AsIPlaySpineAnimation()).Value, 
			_ => 0, 
		};
	}
}
