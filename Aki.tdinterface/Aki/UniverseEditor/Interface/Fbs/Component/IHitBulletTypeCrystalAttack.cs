using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitBulletTypeCrystalAttack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitBulletType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitBulletType.OnlyDropAttack;
			}
			return (EHitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? TrackOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IHitBulletTypeCrystalAttack GetRootAsIHitBulletTypeCrystalAttack(ByteBuffer _bb)
	{
		return GetRootAsIHitBulletTypeCrystalAttack(_bb, default);
	}

	public static IHitBulletTypeCrystalAttack GetRootAsIHitBulletTypeCrystalAttack(ByteBuffer _bb, IHitBulletTypeCrystalAttack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitBulletTypeCrystalAttack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
