using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindSourceBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWindSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWindSourceType.Directional;
			}
			return (EWindSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IWindSourceBase GetRootAsIWindSourceBase(ByteBuffer _bb)
	{
		return GetRootAsIWindSourceBase(_bb, default);
	}

	public static IWindSourceBase GetRootAsIWindSourceBase(ByteBuffer _bb, IWindSourceBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindSourceBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
