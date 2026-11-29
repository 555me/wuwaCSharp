using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientFollowShooterLeisureInteractType_UnionUnion
{
	public IClientFollowShooterLeisureInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IClientFollowShooterLeisureInteractType_UnionUnion()
	{
		Type = IClientFollowShooterLeisureInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClientFollowShooterLeisureInteractTypeT AsIClientFollowShooterLeisureInteractType()
	{
		return As<IClientFollowShooterLeisureInteractTypeT>();
	}

	public static IClientFollowShooterLeisureInteractType_UnionUnion FromIClientFollowShooterLeisureInteractType(IClientFollowShooterLeisureInteractTypeT _iclientfollowshooterleisureinteracttype)
	{
		return new IClientFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterLeisureInteractType,
			Value = _iclientfollowshooterleisureinteracttype
		};
	}

	public IClientFollowShooterResetToPlayerT AsIClientFollowShooterResetToPlayer()
	{
		return As<IClientFollowShooterResetToPlayerT>();
	}

	public static IClientFollowShooterLeisureInteractType_UnionUnion FromIClientFollowShooterResetToPlayer(IClientFollowShooterResetToPlayerT _iclientfollowshooterresettoplayer)
	{
		return new IClientFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterResetToPlayer,
			Value = _iclientfollowshooterresettoplayer
		};
	}

	public IClientFollowShooterPlayAnimationT AsIClientFollowShooterPlayAnimation()
	{
		return As<IClientFollowShooterPlayAnimationT>();
	}

	public static IClientFollowShooterLeisureInteractType_UnionUnion FromIClientFollowShooterPlayAnimation(IClientFollowShooterPlayAnimationT _iclientfollowshooterplayanimation)
	{
		return new IClientFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlayAnimation,
			Value = _iclientfollowshooterplayanimation
		};
	}

	public IClientFollowShooterPlaySkillT AsIClientFollowShooterPlaySkill()
	{
		return As<IClientFollowShooterPlaySkillT>();
	}

	public static IClientFollowShooterLeisureInteractType_UnionUnion FromIClientFollowShooterPlaySkill(IClientFollowShooterPlaySkillT _iclientfollowshooterplayskill)
	{
		return new IClientFollowShooterLeisureInteractType_UnionUnion
		{
			Type = IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlaySkill,
			Value = _iclientfollowshooterplayskill
		};
	}

	public static int Pack(FlatBufferBuilder builder, IClientFollowShooterLeisureInteractType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterLeisureInteractType => IClientFollowShooterLeisureInteractType.Pack(builder, _o.AsIClientFollowShooterLeisureInteractType()).Value, 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterResetToPlayer => IClientFollowShooterResetToPlayer.Pack(builder, _o.AsIClientFollowShooterResetToPlayer()).Value, 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlayAnimation => IClientFollowShooterPlayAnimation.Pack(builder, _o.AsIClientFollowShooterPlayAnimation()).Value, 
			IClientFollowShooterLeisureInteractType_Union.IClientFollowShooterPlaySkill => IClientFollowShooterPlaySkill.Pack(builder, _o.AsIClientFollowShooterPlaySkill()).Value, 
			_ => 0, 
		};
	}
}
