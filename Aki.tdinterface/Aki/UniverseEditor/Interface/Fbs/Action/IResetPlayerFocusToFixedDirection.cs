using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerFocusToFixedDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EResetPlayerFocusType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EResetPlayerFocusType.ResetToDefaultDirection;
			}
			return (EResetPlayerFocusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Direction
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

	public static IResetPlayerFocusToFixedDirection GetRootAsIResetPlayerFocusToFixedDirection(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerFocusToFixedDirection(_bb, default);
	}

	public static IResetPlayerFocusToFixedDirection GetRootAsIResetPlayerFocusToFixedDirection(ByteBuffer _bb, IResetPlayerFocusToFixedDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerFocusToFixedDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
