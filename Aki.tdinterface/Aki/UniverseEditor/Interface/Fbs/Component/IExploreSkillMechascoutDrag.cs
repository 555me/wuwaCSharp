using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillMechascoutDrag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TMechascoutDragType DragTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMechascoutDragType.NONE;
			}
			return (TMechascoutDragType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TriggerPointListLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FinishedActionsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExploreSkillMechascoutDrag GetRootAsIExploreSkillMechascoutDrag(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillMechascoutDrag(_bb, default);
	}

	public static IExploreSkillMechascoutDrag GetRootAsIExploreSkillMechascoutDrag(ByteBuffer _bb, IExploreSkillMechascoutDrag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillMechascoutDrag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DragType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechascoutDragInstant DragTypeAsIMechascoutDragInstant()
	{
		return this.DragType<IMechascoutDragInstant>().Value;
	}

	public IMechascoutDragLongPress DragTypeAsIMechascoutDragLongPress()
	{
		return this.DragType<IMechascoutDragLongPress>().Value;
	}

	public int TriggerPointList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public IActionInfo? FinishedActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
