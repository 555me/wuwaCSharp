using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageRegistered : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMontageConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMontageConfigType.Asset;
			}
			return (EMontageConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IMontageRegistered GetRootAsIMontageRegistered(ByteBuffer _bb)
	{
		return GetRootAsIMontageRegistered(_bb, default);
	}

	public static IMontageRegistered GetRootAsIMontageRegistered(ByteBuffer _bb, IMontageRegistered obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageRegistered __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
