using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillMechaRailParkour : IFlatbufferObject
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

	public TMechaRailParkourInteract InteractTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMechaRailParkourInteract.NONE;
			}
			return (TMechaRailParkourInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExploreSkillMechaRailParkour GetRootAsIExploreSkillMechaRailParkour(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillMechaRailParkour(_bb, default);
	}

	public static IExploreSkillMechaRailParkour GetRootAsIExploreSkillMechaRailParkour(ByteBuffer _bb, IExploreSkillMechaRailParkour obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillMechaRailParkour __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechaRailParkourAttackDestroyInteract InteractTypeAsIMechaRailParkourAttackDestroyInteract()
	{
		return this.InteractType<IMechaRailParkourAttackDestroyInteract>().Value;
	}

	public IMechaRailParkourRailStuntInteract InteractTypeAsIMechaRailParkourRailStuntInteract()
	{
		return this.InteractType<IMechaRailParkourRailStuntInteract>().Value;
	}

	public IMechaRailParkourSwingInteract InteractTypeAsIMechaRailParkourSwingInteract()
	{
		return this.InteractType<IMechaRailParkourSwingInteract>().Value;
	}

	public IMechaRailParkourWallStuntInteract InteractTypeAsIMechaRailParkourWallStuntInteract()
	{
		return this.InteractType<IMechaRailParkourWallStuntInteract>().Value;
	}
}
