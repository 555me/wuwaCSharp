using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeActorMPC : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialType.ChangeMaterialData;
			}
			return (EModifyActorMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MpcData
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

	public static IChangeActorMPC GetRootAsIChangeActorMPC(ByteBuffer _bb)
	{
		return GetRootAsIChangeActorMPC(_bb, default);
	}

	public static IChangeActorMPC GetRootAsIChangeActorMPC(ByteBuffer _bb, IChangeActorMPC obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeActorMPC __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
