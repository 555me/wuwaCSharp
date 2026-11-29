using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGuestOperateUiAnimationType_UnionUnion
{
	public IGuestOperateUiAnimationType_Union Type { get; set; }

	public object Value { get; set; }

	public IGuestOperateUiAnimationType_UnionUnion()
	{
		Type = IGuestOperateUiAnimationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGuestOperateUiAnimationTypeT AsIGuestOperateUiAnimationType()
	{
		return As<IGuestOperateUiAnimationTypeT>();
	}

	public static IGuestOperateUiAnimationType_UnionUnion FromIGuestOperateUiAnimationType(IGuestOperateUiAnimationTypeT _iguestoperateuianimationtype)
	{
		return new IGuestOperateUiAnimationType_UnionUnion
		{
			Type = IGuestOperateUiAnimationType_Union.IGuestOperateUiAnimationType,
			Value = _iguestoperateuianimationtype
		};
	}

	public IPlayGuestUiAnimationT AsIPlayGuestUiAnimation()
	{
		return As<IPlayGuestUiAnimationT>();
	}

	public static IGuestOperateUiAnimationType_UnionUnion FromIPlayGuestUiAnimation(IPlayGuestUiAnimationT _iplayguestuianimation)
	{
		return new IGuestOperateUiAnimationType_UnionUnion
		{
			Type = IGuestOperateUiAnimationType_Union.IPlayGuestUiAnimation,
			Value = _iplayguestuianimation
		};
	}

	public IStopGuestUiAnimationT AsIStopGuestUiAnimation()
	{
		return As<IStopGuestUiAnimationT>();
	}

	public static IGuestOperateUiAnimationType_UnionUnion FromIStopGuestUiAnimation(IStopGuestUiAnimationT _istopguestuianimation)
	{
		return new IGuestOperateUiAnimationType_UnionUnion
		{
			Type = IGuestOperateUiAnimationType_Union.IStopGuestUiAnimation,
			Value = _istopguestuianimation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGuestOperateUiAnimationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGuestOperateUiAnimationType_Union.IGuestOperateUiAnimationType => IGuestOperateUiAnimationType.Pack(builder, _o.AsIGuestOperateUiAnimationType()).Value, 
			IGuestOperateUiAnimationType_Union.IPlayGuestUiAnimation => IPlayGuestUiAnimation.Pack(builder, _o.AsIPlayGuestUiAnimation()).Value, 
			IGuestOperateUiAnimationType_Union.IStopGuestUiAnimation => IStopGuestUiAnimation.Pack(builder, _o.AsIStopGuestUiAnimation()).Value, 
			_ => 0, 
		};
	}
}
