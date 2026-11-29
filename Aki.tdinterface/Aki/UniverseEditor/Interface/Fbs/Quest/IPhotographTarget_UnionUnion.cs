using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographTarget_UnionUnion
{
	public IPhotographTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IPhotographTarget_UnionUnion()
	{
		Type = IPhotographTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographTargetT AsIPhotographTarget()
	{
		return As<IPhotographTargetT>();
	}

	public static IPhotographTarget_UnionUnion FromIPhotographTarget(IPhotographTargetT _iphotographtarget)
	{
		return new IPhotographTarget_UnionUnion
		{
			Type = IPhotographTarget_Union.IPhotographTarget,
			Value = _iphotographtarget
		};
	}

	public IPhotographTargetPlayerT AsIPhotographTargetPlayer()
	{
		return As<IPhotographTargetPlayerT>();
	}

	public static IPhotographTarget_UnionUnion FromIPhotographTargetPlayer(IPhotographTargetPlayerT _iphotographtargetplayer)
	{
		return new IPhotographTarget_UnionUnion
		{
			Type = IPhotographTarget_Union.IPhotographTargetPlayer,
			Value = _iphotographtargetplayer
		};
	}

	public IPhotographTargetRolesOnSceneT AsIPhotographTargetRolesOnScene()
	{
		return As<IPhotographTargetRolesOnSceneT>();
	}

	public static IPhotographTarget_UnionUnion FromIPhotographTargetRolesOnScene(IPhotographTargetRolesOnSceneT _iphotographtargetrolesonscene)
	{
		return new IPhotographTarget_UnionUnion
		{
			Type = IPhotographTarget_Union.IPhotographTargetRolesOnScene,
			Value = _iphotographtargetrolesonscene
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhotographTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhotographTarget_Union.IPhotographTarget => IPhotographTarget.Pack(builder, _o.AsIPhotographTarget()).Value, 
			IPhotographTarget_Union.IPhotographTargetPlayer => IPhotographTargetPlayer.Pack(builder, _o.AsIPhotographTargetPlayer()).Value, 
			IPhotographTarget_Union.IPhotographTargetRolesOnScene => IPhotographTargetRolesOnScene.Pack(builder, _o.AsIPhotographTargetRolesOnScene()).Value, 
			_ => 0, 
		};
	}
}
