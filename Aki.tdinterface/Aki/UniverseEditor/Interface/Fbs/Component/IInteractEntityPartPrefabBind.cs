using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractEntityPartPrefabBind : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEntityPartBindType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEntityPartBindType.Prefab;
			}
			return (EInteractEntityPartBindType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OptionPointsLength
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

	public static IInteractEntityPartPrefabBind GetRootAsIInteractEntityPartPrefabBind(ByteBuffer _bb)
	{
		return GetRootAsIInteractEntityPartPrefabBind(_bb, default);
	}

	public static IInteractEntityPartPrefabBind GetRootAsIInteractEntityPartPrefabBind(ByteBuffer _bb, IInteractEntityPartPrefabBind obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractEntityPartPrefabBind __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInteractEntityPartPrefabOptionPoint? OptionPoints(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInteractEntityPartPrefabOptionPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
