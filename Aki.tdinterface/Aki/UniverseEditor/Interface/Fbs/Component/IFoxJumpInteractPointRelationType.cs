using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFoxJumpInteractPointRelationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFoxJumpInteractPointRelationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFoxJumpInteractPointRelationType.ThisEntity;
			}
			return (EFoxJumpInteractPointRelationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RaycastDestOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFoxJumpInteractPointRelationType GetRootAsIFoxJumpInteractPointRelationType(ByteBuffer _bb)
	{
		return GetRootAsIFoxJumpInteractPointRelationType(_bb, default);
	}

	public static IFoxJumpInteractPointRelationType GetRootAsIFoxJumpInteractPointRelationType(ByteBuffer _bb, IFoxJumpInteractPointRelationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxJumpInteractPointRelationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
