using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ICustomShapeAreaConflictSelector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaConflictSelector Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaConflictSelector.Quest;
			}
			return (EAreaConflictSelector)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAreaConflictCheckTriggerShape ShapeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAreaConflictCheckTriggerShape.NONE;
			}
			return (TAreaConflictCheckTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rotator
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICustomShapeAreaConflictSelector GetRootAsICustomShapeAreaConflictSelector(ByteBuffer _bb)
	{
		return GetRootAsICustomShapeAreaConflictSelector(_bb, default);
	}

	public static ICustomShapeAreaConflictSelector GetRootAsICustomShapeAreaConflictSelector(ByteBuffer _bb, ICustomShapeAreaConflictSelector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomShapeAreaConflictSelector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Shape<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape()
	{
		return this.Shape<IBoxTriggerShape>().Value;
	}

	public ICylinderTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_ICylinderTriggerShape()
	{
		return this.Shape<ICylinderTriggerShape>().Value;
	}

	public ISphereTriggerShape ShapeAsAki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape()
	{
		return this.Shape<ISphereTriggerShape>().Value;
	}
}
