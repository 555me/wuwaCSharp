using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBatchBulletCasterComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string WarningEffect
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

	public EBatchBulletMovementType MovementType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBatchBulletMovementType.Sprint;
			}
			return (EBatchBulletMovementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BulletListLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BatchListLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBatchBulletCasterComponent GetRootAsIBatchBulletCasterComponent(ByteBuffer _bb)
	{
		return GetRootAsIBatchBulletCasterComponent(_bb, default);
	}

	public static IBatchBulletCasterComponent GetRootAsIBatchBulletCasterComponent(ByteBuffer _bb, IBatchBulletCasterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBatchBulletCasterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPosRot? BulletList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPosRot).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IBatchBulletItem? BatchList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IBatchBulletItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
