using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICreatePrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PosEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TPrefabConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPrefabConfig.NONE;
			}
			return (TPrefabConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarNameType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICreatePrefab GetRootAsICreatePrefab(ByteBuffer _bb)
	{
		return GetRootAsICreatePrefab(_bb, default);
	}

	public static ICreatePrefab GetRootAsICreatePrefab(ByteBuffer _bb, ICreatePrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICreatePrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPrefabConfig ConfigAsIPrefabConfig()
	{
		return this.Config<IPrefabConfig>().Value;
	}

	public IRandomPrefabConfig ConfigAsIRandomPrefabConfig()
	{
		return this.Config<IRandomPrefabConfig>().Value;
	}

	public IRoguePrefabConfig ConfigAsIRoguePrefabConfig()
	{
		return this.Config<IRoguePrefabConfig>().Value;
	}

	public IRoleTowerPrefabConfig ConfigAsIRoleTowerPrefabConfig()
	{
		return this.Config<IRoleTowerPrefabConfig>().Value;
	}

	public ISlashTowerPrefabConfig ConfigAsISlashTowerPrefabConfig()
	{
		return this.Config<ISlashTowerPrefabConfig>().Value;
	}

	public ITowerDungeonPrefabConfig ConfigAsITowerDungeonPrefabConfig()
	{
		return this.Config<ITowerDungeonPrefabConfig>().Value;
	}

	public TTable? VarName<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarNameAsIConstVarRef()
	{
		return this.VarName<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarNameAsIGlobalVarRef()
	{
		return this.VarName<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarNameAsIOtherVarRef()
	{
		return this.VarName<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarNameAsISelfVarRef()
	{
		return this.VarName<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarNameAsISystemVarRef()
	{
		return this.VarName<ISystemVarRef>().Value;
	}
}
