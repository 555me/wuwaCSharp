using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TClientFollowShooterLeisureTypeUnion
{
	public TClientFollowShooterLeisureType Type { get; set; }

	public object Value { get; set; }

	public TClientFollowShooterLeisureTypeUnion()
	{
		Type = TClientFollowShooterLeisureType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientFollowShooterPlayAnimationT AsIClientFollowShooterPlayAnimation()
	{
		return As<IClientFollowShooterPlayAnimationT>();
	}

	public static TClientFollowShooterLeisureTypeUnion FromIClientFollowShooterPlayAnimation(IClientFollowShooterPlayAnimationT _iclientfollowshooterplayanimation)
	{
		return new TClientFollowShooterLeisureTypeUnion
		{
			Type = TClientFollowShooterLeisureType.IClientFollowShooterPlayAnimation,
			Value = _iclientfollowshooterplayanimation
		};
	}

	public IClientFollowShooterPlaySkillT AsIClientFollowShooterPlaySkill()
	{
		return As<IClientFollowShooterPlaySkillT>();
	}

	public static TClientFollowShooterLeisureTypeUnion FromIClientFollowShooterPlaySkill(IClientFollowShooterPlaySkillT _iclientfollowshooterplayskill)
	{
		return new TClientFollowShooterLeisureTypeUnion
		{
			Type = TClientFollowShooterLeisureType.IClientFollowShooterPlaySkill,
			Value = _iclientfollowshooterplayskill
		};
	}

	public IClientFollowShooterResetToPlayerT AsIClientFollowShooterResetToPlayer()
	{
		return As<IClientFollowShooterResetToPlayerT>();
	}

	public static TClientFollowShooterLeisureTypeUnion FromIClientFollowShooterResetToPlayer(IClientFollowShooterResetToPlayerT _iclientfollowshooterresettoplayer)
	{
		return new TClientFollowShooterLeisureTypeUnion
		{
			Type = TClientFollowShooterLeisureType.IClientFollowShooterResetToPlayer,
			Value = _iclientfollowshooterresettoplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, TClientFollowShooterLeisureTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TClientFollowShooterLeisureType.IClientFollowShooterPlayAnimation => IClientFollowShooterPlayAnimation.Pack(builder, _o.AsIClientFollowShooterPlayAnimation()).Value, 
			TClientFollowShooterLeisureType.IClientFollowShooterPlaySkill => IClientFollowShooterPlaySkill.Pack(builder, _o.AsIClientFollowShooterPlaySkill()).Value, 
			TClientFollowShooterLeisureType.IClientFollowShooterResetToPlayer => IClientFollowShooterResetToPlayer.Pack(builder, _o.AsIClientFollowShooterResetToPlayer()).Value, 
			_ => 0, 
		};
	}
}
