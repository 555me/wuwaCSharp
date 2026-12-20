using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IFollowShooterJellyFishAbility : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowShooterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowShooterType.JellyFish;
			}
			return (EFollowShooterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AbilitiesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IFollowShooterJellyFishAbility GetRootAsIFollowShooterJellyFishAbility(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterJellyFishAbility(_bb, default);
	}

	public static IFollowShooterJellyFishAbility GetRootAsIFollowShooterJellyFishAbility(ByteBuffer _bb, IFollowShooterJellyFishAbility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterJellyFishAbility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EJellyFishAbilityType Abilities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return EJellyFishAbilityType.Shine;
		}
		return (EJellyFishAbilityType)__p.bb.Get(__p.__vector(num) + j);
	}
}
