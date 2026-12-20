using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifySelfSceneItemAttributeTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeEntityPrefabPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeEntityPrefabPerformanceType.Target;
			}
			return (EChangeEntityPrefabPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAddTag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PerformanceTagLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IModifySelfSceneItemAttributeTag GetRootAsIModifySelfSceneItemAttributeTag(ByteBuffer _bb)
	{
		return GetRootAsIModifySelfSceneItemAttributeTag(_bb, default);
	}

	public static IModifySelfSceneItemAttributeTag GetRootAsIModifySelfSceneItemAttributeTag(ByteBuffer _bb, IModifySelfSceneItemAttributeTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifySelfSceneItemAttributeTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PerformanceTag(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
