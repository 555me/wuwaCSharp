using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindDirectional : IFlatbufferObject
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

	public IVectorInfo? Rot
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

	public int GradesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IWindDirectional GetRootAsIWindDirectional(ByteBuffer _bb)
	{
		return GetRootAsIWindDirectional(_bb, default);
	}

	public static IWindDirectional GetRootAsIWindDirectional(ByteBuffer _bb, IWindDirectional obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindDirectional __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWindDirectionalStateGrade? Grades(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IWindDirectionalStateGrade).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
