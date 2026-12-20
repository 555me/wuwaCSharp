using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUniformMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveMotion.UniformMotion;
			}
			return (EMoveMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static IUniformMotion GetRootAsIUniformMotion(ByteBuffer _bb)
	{
		return GetRootAsIUniformMotion(_bb, default);
	}

	public static IUniformMotion GetRootAsIUniformMotion(ByteBuffer _bb, IUniformMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUniformMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
