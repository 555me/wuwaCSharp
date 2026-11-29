using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IFollowShooterAbilityType_UnionUnion
{
	public IFollowShooterAbilityType_Union Type { get; set; }

	public object Value { get; set; }

	public IFollowShooterAbilityType_UnionUnion()
	{
		Type = IFollowShooterAbilityType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowShooterAbilityTypeT AsIFollowShooterAbilityType()
	{
		return As<IFollowShooterAbilityTypeT>();
	}

	public static IFollowShooterAbilityType_UnionUnion FromIFollowShooterAbilityType(IFollowShooterAbilityTypeT _ifollowshooterabilitytype)
	{
		return new IFollowShooterAbilityType_UnionUnion
		{
			Type = IFollowShooterAbilityType_Union.IFollowShooterAbilityType,
			Value = _ifollowshooterabilitytype
		};
	}

	public IFollowShooterJellyFishAbilityT AsIFollowShooterJellyFishAbility()
	{
		return As<IFollowShooterJellyFishAbilityT>();
	}

	public static IFollowShooterAbilityType_UnionUnion FromIFollowShooterJellyFishAbility(IFollowShooterJellyFishAbilityT _ifollowshooterjellyfishability)
	{
		return new IFollowShooterAbilityType_UnionUnion
		{
			Type = IFollowShooterAbilityType_Union.IFollowShooterJellyFishAbility,
			Value = _ifollowshooterjellyfishability
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFollowShooterAbilityType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFollowShooterAbilityType_Union.IFollowShooterAbilityType => IFollowShooterAbilityType.Pack(builder, _o.AsIFollowShooterAbilityType()).Value, 
			IFollowShooterAbilityType_Union.IFollowShooterJellyFishAbility => IFollowShooterJellyFishAbility.Pack(builder, _o.AsIFollowShooterJellyFishAbility()).Value, 
			_ => 0, 
		};
	}
}
