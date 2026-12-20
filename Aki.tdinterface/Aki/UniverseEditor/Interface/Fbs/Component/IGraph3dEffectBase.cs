using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dEffectBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGraph3dEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGraph3dEffectType.FireBoxFish;
			}
			return (EGraph3dEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGraph3dEffectBase GetRootAsIGraph3dEffectBase(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dEffectBase(_bb, default);
	}

	public static IGraph3dEffectBase GetRootAsIGraph3dEffectBase(ByteBuffer _bb, IGraph3dEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
