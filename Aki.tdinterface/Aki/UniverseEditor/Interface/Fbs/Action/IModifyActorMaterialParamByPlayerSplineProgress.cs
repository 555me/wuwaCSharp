using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamByPlayerSplineProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTargetType.Player;
			}
			return (ECommonTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IModifyActorMaterialParamByPlayerSplineProgress GetRootAsIModifyActorMaterialParamByPlayerSplineProgress(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamByPlayerSplineProgress(_bb, default);
	}

	public static IModifyActorMaterialParamByPlayerSplineProgress GetRootAsIModifyActorMaterialParamByPlayerSplineProgress(ByteBuffer _bb, IModifyActorMaterialParamByPlayerSplineProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamByPlayerSplineProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
