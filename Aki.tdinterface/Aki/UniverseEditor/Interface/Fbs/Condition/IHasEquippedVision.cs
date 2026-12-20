using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHasEquippedVision : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFormationRoleInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFormationRoleInfoType.RoleLevel;
			}
			return (EFormationRoleInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHasEquippedVisionType Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHasEquippedVisionType.AnyRole;
			}
			return (EHasEquippedVisionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IHasEquippedVision GetRootAsIHasEquippedVision(ByteBuffer _bb)
	{
		return GetRootAsIHasEquippedVision(_bb, default);
	}

	public static IHasEquippedVision GetRootAsIHasEquippedVision(ByteBuffer _bb, IHasEquippedVision obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHasEquippedVision __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
