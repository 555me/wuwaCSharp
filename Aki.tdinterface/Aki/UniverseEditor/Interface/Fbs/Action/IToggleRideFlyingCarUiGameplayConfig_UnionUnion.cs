using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleRideFlyingCarUiGameplayConfig_UnionUnion
{
	public IToggleRideFlyingCarUiGameplayConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IToggleRideFlyingCarUiGameplayConfig_UnionUnion()
	{
		Type = IToggleRideFlyingCarUiGameplayConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IToggleRideFlyingCarUiGameplayConfigT AsIToggleRideFlyingCarUiGameplayConfig()
	{
		return As<IToggleRideFlyingCarUiGameplayConfigT>();
	}

	public static IToggleRideFlyingCarUiGameplayConfig_UnionUnion FromIToggleRideFlyingCarUiGameplayConfig(IToggleRideFlyingCarUiGameplayConfigT _itogglerideflyingcaruigameplayconfig)
	{
		return new IToggleRideFlyingCarUiGameplayConfig_UnionUnion
		{
			Type = IToggleRideFlyingCarUiGameplayConfig_Union.IToggleRideFlyingCarUiGameplayConfig,
			Value = _itogglerideflyingcaruigameplayconfig
		};
	}

	public IEnableRideFlyingCarUiGameplayT AsIEnableRideFlyingCarUiGameplay()
	{
		return As<IEnableRideFlyingCarUiGameplayT>();
	}

	public static IToggleRideFlyingCarUiGameplayConfig_UnionUnion FromIEnableRideFlyingCarUiGameplay(IEnableRideFlyingCarUiGameplayT _ienablerideflyingcaruigameplay)
	{
		return new IToggleRideFlyingCarUiGameplayConfig_UnionUnion
		{
			Type = IToggleRideFlyingCarUiGameplayConfig_Union.IEnableRideFlyingCarUiGameplay,
			Value = _ienablerideflyingcaruigameplay
		};
	}

	public IDisableRideFlyingCarUiGameplayT AsIDisableRideFlyingCarUiGameplay()
	{
		return As<IDisableRideFlyingCarUiGameplayT>();
	}

	public static IToggleRideFlyingCarUiGameplayConfig_UnionUnion FromIDisableRideFlyingCarUiGameplay(IDisableRideFlyingCarUiGameplayT _idisablerideflyingcaruigameplay)
	{
		return new IToggleRideFlyingCarUiGameplayConfig_UnionUnion
		{
			Type = IToggleRideFlyingCarUiGameplayConfig_Union.IDisableRideFlyingCarUiGameplay,
			Value = _idisablerideflyingcaruigameplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, IToggleRideFlyingCarUiGameplayConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IToggleRideFlyingCarUiGameplayConfig_Union.IToggleRideFlyingCarUiGameplayConfig => IToggleRideFlyingCarUiGameplayConfig.Pack(builder, _o.AsIToggleRideFlyingCarUiGameplayConfig()).Value, 
			IToggleRideFlyingCarUiGameplayConfig_Union.IEnableRideFlyingCarUiGameplay => IEnableRideFlyingCarUiGameplay.Pack(builder, _o.AsIEnableRideFlyingCarUiGameplay()).Value, 
			IToggleRideFlyingCarUiGameplayConfig_Union.IDisableRideFlyingCarUiGameplay => IDisableRideFlyingCarUiGameplay.Pack(builder, _o.AsIDisableRideFlyingCarUiGameplay()).Value, 
			_ => 0, 
		};
	}
}
