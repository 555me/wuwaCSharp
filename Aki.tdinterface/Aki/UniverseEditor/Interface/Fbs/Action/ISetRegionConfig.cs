using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetRegionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERegionConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERegionConfigType.Mpc;
			}
			return (ERegionConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetRegionConfig GetRootAsISetRegionConfig(ByteBuffer _bb)
	{
		return GetRootAsISetRegionConfig(_bb, default);
	}

	public static ISetRegionConfig GetRootAsISetRegionConfig(ByteBuffer _bb, ISetRegionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetRegionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
