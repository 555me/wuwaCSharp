using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupDestroyListenConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETemplateEntityGroupType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETemplateEntityGroupType.None;
			}
			return (ETemplateEntityGroupType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OnTriggerActionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IChangeTemplateInstanceStateConfig? ChangeInstanceStateConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IChangeTemplateInstanceStateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IGroupDestroyListenConfig GetRootAsIGroupDestroyListenConfig(ByteBuffer _bb)
	{
		return GetRootAsIGroupDestroyListenConfig(_bb, default);
	}

	public static IGroupDestroyListenConfig GetRootAsIGroupDestroyListenConfig(ByteBuffer _bb, IGroupDestroyListenConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupDestroyListenConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? OnTriggerActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
