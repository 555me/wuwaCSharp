using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TToggleRideFlyingCarUiGameplayUnion
{
	public TToggleRideFlyingCarUiGameplay Type { get; set; }

	public object Value { get; set; }

	public TToggleRideFlyingCarUiGameplayUnion()
	{
		Type = TToggleRideFlyingCarUiGameplay.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableRideFlyingCarUiGameplayT AsIDisableRideFlyingCarUiGameplay()
	{
		return As<IDisableRideFlyingCarUiGameplayT>();
	}

	public static TToggleRideFlyingCarUiGameplayUnion FromIDisableRideFlyingCarUiGameplay(IDisableRideFlyingCarUiGameplayT _idisablerideflyingcaruigameplay)
	{
		return new TToggleRideFlyingCarUiGameplayUnion
		{
			Type = TToggleRideFlyingCarUiGameplay.IDisableRideFlyingCarUiGameplay,
			Value = _idisablerideflyingcaruigameplay
		};
	}

	public IEnableRideFlyingCarUiGameplayT AsIEnableRideFlyingCarUiGameplay()
	{
		return As<IEnableRideFlyingCarUiGameplayT>();
	}

	public static TToggleRideFlyingCarUiGameplayUnion FromIEnableRideFlyingCarUiGameplay(IEnableRideFlyingCarUiGameplayT _ienablerideflyingcaruigameplay)
	{
		return new TToggleRideFlyingCarUiGameplayUnion
		{
			Type = TToggleRideFlyingCarUiGameplay.IEnableRideFlyingCarUiGameplay,
			Value = _ienablerideflyingcaruigameplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, TToggleRideFlyingCarUiGameplayUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TToggleRideFlyingCarUiGameplay.IDisableRideFlyingCarUiGameplay => IDisableRideFlyingCarUiGameplay.Pack(builder, _o.AsIDisableRideFlyingCarUiGameplay()).Value, 
			TToggleRideFlyingCarUiGameplay.IEnableRideFlyingCarUiGameplay => IEnableRideFlyingCarUiGameplay.Pack(builder, _o.AsIEnableRideFlyingCarUiGameplay()).Value, 
			_ => 0, 
		};
	}
}
