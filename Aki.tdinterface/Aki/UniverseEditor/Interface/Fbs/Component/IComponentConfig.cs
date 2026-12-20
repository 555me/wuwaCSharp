using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IComponentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BaseActionsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ActionsByComponent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IComponentConfig GetRootAsIComponentConfig(ByteBuffer _bb)
	{
		return GetRootAsIComponentConfig(_bb, default);
	}

	public static IComponentConfig GetRootAsIComponentConfig(ByteBuffer _bb, IComponentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComponentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EAction BaseActions(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EAction.Undefined;
		}
		return (EAction)__p.bb.GetUshort(__p.__vector(num) + j * 2);
	}
}
