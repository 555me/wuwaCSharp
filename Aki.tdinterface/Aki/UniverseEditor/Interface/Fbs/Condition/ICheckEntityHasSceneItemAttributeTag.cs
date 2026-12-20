using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityHasSceneItemAttributeTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECheckEntityPerformanceAttributeType CheckType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECheckEntityPerformanceAttributeType.MatchAll;
			}
			return (ECheckEntityPerformanceAttributeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TagsLength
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

	public static ICheckEntityHasSceneItemAttributeTag GetRootAsICheckEntityHasSceneItemAttributeTag(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityHasSceneItemAttributeTag(_bb, default);
	}

	public static ICheckEntityHasSceneItemAttributeTag GetRootAsICheckEntityHasSceneItemAttributeTag(ByteBuffer _bb, ICheckEntityHasSceneItemAttributeTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityHasSceneItemAttributeTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Tags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
