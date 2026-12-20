using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUpdateTrialCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharacterGroupNewLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool AutoChange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CreateTempTeam
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IActiveRange? ActiveRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IActiveRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EnterRangeEntitiesLength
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

	public bool EnableMapAndTeleport
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DungeonListLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsRemoveTips
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TVarRef IsDisableRollBackRestoreCharacterType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IUpdateTrialCharacter GetRootAsIUpdateTrialCharacter(ByteBuffer _bb)
	{
		return GetRootAsIUpdateTrialCharacter(_bb, default);
	}

	public static IUpdateTrialCharacter GetRootAsIUpdateTrialCharacter(ByteBuffer _bb, IUpdateTrialCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUpdateTrialCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICharacterGroupNew? CharacterGroupNew(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ICharacterGroupNew).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EnterRangeEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int DungeonList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? IsDisableRollBackRestoreCharacter<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsDisableRollBackRestoreCharacterAsIConstVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsDisableRollBackRestoreCharacterAsIGlobalVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsDisableRollBackRestoreCharacterAsIOtherVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsDisableRollBackRestoreCharacterAsISelfVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsDisableRollBackRestoreCharacterAsISystemVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<ISystemVarRef>().Value;
	}
}
