using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHeadStateViewConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHeadStateViewType HeadStateViewType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHeadStateViewType.None;
			}
			return (EHeadStateViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ZOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ForwardOffset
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

	public string HeadStateSocketName
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IHeadStateViewConfig GetRootAsIHeadStateViewConfig(ByteBuffer _bb)
	{
		return GetRootAsIHeadStateViewConfig(_bb, default);
	}

	public static IHeadStateViewConfig GetRootAsIHeadStateViewConfig(ByteBuffer _bb, IHeadStateViewConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHeadStateViewConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
