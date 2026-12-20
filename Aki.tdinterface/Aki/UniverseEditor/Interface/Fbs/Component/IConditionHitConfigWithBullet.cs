using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionHitConfigWithBullet : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public THitBulletType HitBulletsType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IConditionHitConfigWithBullet GetRootAsIConditionHitConfigWithBullet(ByteBuffer _bb)
	{
		return GetRootAsIConditionHitConfigWithBullet(_bb, default);
	}

	public static IConditionHitConfigWithBullet GetRootAsIConditionHitConfigWithBullet(ByteBuffer _bb, IConditionHitConfigWithBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionHitConfigWithBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HitBullets<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletsAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullets<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletsAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullets<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletsAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullets<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeMechaAttack HitBulletsAsIHitBulletTypeMechaAttack()
	{
		return this.HitBullets<IHitBulletTypeMechaAttack>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletsAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullets<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletsAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletsAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}
}
