using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterial : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorRefsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TModifyActorMaterialType ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModifyActorMaterialType.NONE;
			}
			return (TModifyActorMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModifyActorMaterial GetRootAsIModifyActorMaterial(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterial(_bb, default);
	}

	public static IModifyActorMaterial GetRootAsIModifyActorMaterial(ByteBuffer _bb, IModifyActorMaterial obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterial __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorRef? ActorRefs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChangeActorMaterialData ConfigAsIChangeActorMaterialData()
	{
		return this.Config<IChangeActorMaterialData>().Value;
	}

	public IChangeActorMPC ConfigAsIChangeActorMPC()
	{
		return this.Config<IChangeActorMPC>().Value;
	}
}
