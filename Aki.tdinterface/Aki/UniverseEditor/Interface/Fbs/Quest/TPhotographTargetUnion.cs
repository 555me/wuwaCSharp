using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TPhotographTargetUnion
{
	public TPhotographTarget Type { get; set; }

	public object Value { get; set; }

	public TPhotographTargetUnion()
	{
		Type = TPhotographTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographTargetPlayerT AsIPhotographTargetPlayer()
	{
		return As<IPhotographTargetPlayerT>();
	}

	public static TPhotographTargetUnion FromIPhotographTargetPlayer(IPhotographTargetPlayerT _iphotographtargetplayer)
	{
		return new TPhotographTargetUnion
		{
			Type = TPhotographTarget.IPhotographTargetPlayer,
			Value = _iphotographtargetplayer
		};
	}

	public IPhotographTargetRolesOnSceneT AsIPhotographTargetRolesOnScene()
	{
		return As<IPhotographTargetRolesOnSceneT>();
	}

	public static TPhotographTargetUnion FromIPhotographTargetRolesOnScene(IPhotographTargetRolesOnSceneT _iphotographtargetrolesonscene)
	{
		return new TPhotographTargetUnion
		{
			Type = TPhotographTarget.IPhotographTargetRolesOnScene,
			Value = _iphotographtargetrolesonscene
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhotographTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhotographTarget.IPhotographTargetPlayer => IPhotographTargetPlayer.Pack(builder, _o.AsIPhotographTargetPlayer()).Value, 
			TPhotographTarget.IPhotographTargetRolesOnScene => IPhotographTargetRolesOnScene.Pack(builder, _o.AsIPhotographTargetRolesOnScene()).Value, 
			_ => 0, 
		};
	}
}
