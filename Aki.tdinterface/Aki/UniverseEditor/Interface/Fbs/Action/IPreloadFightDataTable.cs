using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadFightDataTable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPreloadObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return (EPreloadObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECharacterDtLoadType LoadType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECharacterDtLoadType.Common;
			}
			return (ECharacterDtLoadType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPreloadFightDataTable GetRootAsIPreloadFightDataTable(ByteBuffer _bb)
	{
		return GetRootAsIPreloadFightDataTable(_bb, default);
	}

	public static IPreloadFightDataTable GetRootAsIPreloadFightDataTable(ByteBuffer _bb, IPreloadFightDataTable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadFightDataTable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
