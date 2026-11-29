using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterLeisureInteractType_UnionUnion
{
	public IFollowShooterLeisureInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IFollowShooterLeisureInteractType_UnionUnion()
	{
		Type = IFollowShooterLeisureInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowShooterLeisureInteractTypeT AsIFollowShooterLeisureInteractType()
	{
		return As<IFollowShooterLeisureInteractTypeT>();
	}

	public static IFollowShooterLeisureInteractType_UnionUnion FromIFollowShooterLeisureInteractType(IFollowShooterLeisureInteractTypeT _ifollowshooterleisureinteracttype)
	{
		return new IFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IFollowShooterLeisureInteractType_Union.IFollowShooterLeisureInteractType,
			Value = _ifollowshooterleisureinteracttype
		};
	}

	public IFollowShooterResetToPlayerT AsIFollowShooterResetToPlayer()
	{
		return As<IFollowShooterResetToPlayerT>();
	}

	public static IFollowShooterLeisureInteractType_UnionUnion FromIFollowShooterResetToPlayer(IFollowShooterResetToPlayerT _ifollowshooterresettoplayer)
	{
		return new IFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IFollowShooterLeisureInteractType_Union.IFollowShooterResetToPlayer,
			Value = _ifollowshooterresettoplayer
		};
	}

	public IFollowShooterLeaveThrowInteractionPointT AsIFollowShooterLeaveThrowInteractionPoint()
	{
		return As<IFollowShooterLeaveThrowInteractionPointT>();
	}

	public static IFollowShooterLeisureInteractType_UnionUnion FromIFollowShooterLeaveThrowInteractionPoint(IFollowShooterLeaveThrowInteractionPointT _ifollowshooterleavethrowinteractionpoint)
	{
		return new IFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IFollowShooterLeisureInteractType_Union.IFollowShooterLeaveThrowInteractionPoint,
			Value = _ifollowshooterleavethrowinteractionpoint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFollowShooterLeisureInteractType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFollowShooterLeisureInteractType_Union.IFollowShooterLeisureInteractType => IFollowShooterLeisureInteractType.Pack(builder, _o.AsIFollowShooterLeisureInteractType()).Value, 
			IFollowShooterLeisureInteractType_Union.IFollowShooterResetToPlayer => IFollowShooterResetToPlayer.Pack(builder, _o.AsIFollowShooterResetToPlayer()).Value, 
			IFollowShooterLeisureInteractType_Union.IFollowShooterLeaveThrowInteractionPoint => IFollowShooterLeaveThrowInteractionPoint.Pack(builder, _o.AsIFollowShooterLeaveThrowInteractionPoint()).Value, 
			_ => 0, 
		};
	}
}
