using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFollowShooterLeisureTypeUnion
{
	public TFollowShooterLeisureType Type { get; set; }

	public object Value { get; set; }

	public TFollowShooterLeisureTypeUnion()
	{
		Type = TFollowShooterLeisureType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowShooterLeaveThrowInteractionPointT AsIFollowShooterLeaveThrowInteractionPoint()
	{
		return As<IFollowShooterLeaveThrowInteractionPointT>();
	}

	public static TFollowShooterLeisureTypeUnion FromIFollowShooterLeaveThrowInteractionPoint(IFollowShooterLeaveThrowInteractionPointT _ifollowshooterleavethrowinteractionpoint)
	{
		return new TFollowShooterLeisureTypeUnion
		{
			Type = TFollowShooterLeisureType.IFollowShooterLeaveThrowInteractionPoint,
			Value = _ifollowshooterleavethrowinteractionpoint
		};
	}

	public IFollowShooterResetToPlayerT AsIFollowShooterResetToPlayer()
	{
		return As<IFollowShooterResetToPlayerT>();
	}

	public static TFollowShooterLeisureTypeUnion FromIFollowShooterResetToPlayer(IFollowShooterResetToPlayerT _ifollowshooterresettoplayer)
	{
		return new TFollowShooterLeisureTypeUnion
		{
			Type = TFollowShooterLeisureType.IFollowShooterResetToPlayer,
			Value = _ifollowshooterresettoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFollowShooterLeisureTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFollowShooterLeisureType.IFollowShooterLeaveThrowInteractionPoint => IFollowShooterLeaveThrowInteractionPoint.Pack(builder, _o.AsIFollowShooterLeaveThrowInteractionPoint()).Value, 
			TFollowShooterLeisureType.IFollowShooterResetToPlayer => IFollowShooterResetToPlayer.Pack(builder, _o.AsIFollowShooterResetToPlayer()).Value, 
			_ => 0, 
		};
	}
}
