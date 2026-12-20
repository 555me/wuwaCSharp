using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetJigsawItemType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetJigsawItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetJigsawItemType.MoveJigsawItem;
			}
			return (ESetJigsawItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetJigsawItemType GetRootAsISetJigsawItemType(ByteBuffer _bb)
	{
		return GetRootAsISetJigsawItemType(_bb, default);
	}

	public static ISetJigsawItemType GetRootAsISetJigsawItemType(ByteBuffer _bb, ISetJigsawItemType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetJigsawItemType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
