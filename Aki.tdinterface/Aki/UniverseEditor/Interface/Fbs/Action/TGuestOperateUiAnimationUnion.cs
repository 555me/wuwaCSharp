using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TGuestOperateUiAnimationUnion
{
	public TGuestOperateUiAnimation Type { get; set; }

	public object Value { get; set; }

	public TGuestOperateUiAnimationUnion()
	{
		Type = TGuestOperateUiAnimation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayGuestUiAnimationT AsIPlayGuestUiAnimation()
	{
		return As<IPlayGuestUiAnimationT>();
	}

	public static TGuestOperateUiAnimationUnion FromIPlayGuestUiAnimation(IPlayGuestUiAnimationT _iplayguestuianimation)
	{
		return new TGuestOperateUiAnimationUnion
		{
			Type = TGuestOperateUiAnimation.IPlayGuestUiAnimation,
			Value = _iplayguestuianimation
		};
	}

	public IStopGuestUiAnimationT AsIStopGuestUiAnimation()
	{
		return As<IStopGuestUiAnimationT>();
	}

	public static TGuestOperateUiAnimationUnion FromIStopGuestUiAnimation(IStopGuestUiAnimationT _istopguestuianimation)
	{
		return new TGuestOperateUiAnimationUnion
		{
			Type = TGuestOperateUiAnimation.IStopGuestUiAnimation,
			Value = _istopguestuianimation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGuestOperateUiAnimationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGuestOperateUiAnimation.IPlayGuestUiAnimation => IPlayGuestUiAnimation.Pack(builder, _o.AsIPlayGuestUiAnimation()).Value, 
			TGuestOperateUiAnimation.IStopGuestUiAnimation => IStopGuestUiAnimation.Pack(builder, _o.AsIStopGuestUiAnimation()).Value, 
			_ => 0, 
		};
	}
}
