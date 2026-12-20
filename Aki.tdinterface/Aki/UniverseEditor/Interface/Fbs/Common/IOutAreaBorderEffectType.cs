using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderEffectType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderEffectType.BuffId;
			}
			return (EOutAreaBorderEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IOutAreaBorderEffectType GetRootAsIOutAreaBorderEffectType(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderEffectType(_bb, default);
	}

	public static IOutAreaBorderEffectType GetRootAsIOutAreaBorderEffectType(ByteBuffer _bb, IOutAreaBorderEffectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderEffectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
