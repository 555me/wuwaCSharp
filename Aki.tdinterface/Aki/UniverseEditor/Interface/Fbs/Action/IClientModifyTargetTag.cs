using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientModifyTargetTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsAddTag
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

	public TClientModifyTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientModifyTarget.NONE;
			}
			return (TClientModifyTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PerformanceTagLength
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

	public static IClientModifyTargetTag GetRootAsIClientModifyTargetTag(ByteBuffer _bb)
	{
		return GetRootAsIClientModifyTargetTag(_bb, default);
	}

	public static IClientModifyTargetTag GetRootAsIClientModifyTargetTag(ByteBuffer _bb, IClientModifyTargetTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientModifyTargetTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientModifyPlayerTarget TargetAsIClientModifyPlayerTarget()
	{
		return this.Target<IClientModifyPlayerTarget>().Value;
	}

	public IClientModifySelfTarget TargetAsIClientModifySelfTarget()
	{
		return this.Target<IClientModifySelfTarget>().Value;
	}

	public string PerformanceTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
