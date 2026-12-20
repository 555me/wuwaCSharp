using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBlendAnimTargetBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBlendAnimTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBlendAnimTarget.Player;
			}
			return (EBlendAnimTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBlendAnimTargetBase GetRootAsIBlendAnimTargetBase(ByteBuffer _bb)
	{
		return GetRootAsIBlendAnimTargetBase(_bb, default);
	}

	public static IBlendAnimTargetBase GetRootAsIBlendAnimTargetBase(ByteBuffer _bb, IBlendAnimTargetBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlendAnimTargetBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
