using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishRollBlock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CenterEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InteractEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InteractTypesLength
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

	public int LaunchMethodTypeLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LaunchMethodLength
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

	public int RollBlockGroupId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RollBlockTemplateId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TVarRef CurrentDifficultyVarRefType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef AllDifficultyCountVarRefType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnterActionsLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExitActionsLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CompleteActionsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFinishRollBlock GetRootAsIFinishRollBlock(ByteBuffer _bb)
	{
		return GetRootAsIFinishRollBlock(_bb, default);
	}

	public static IFinishRollBlock GetRootAsIFinishRollBlock(ByteBuffer _bb, IFinishRollBlock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishRollBlock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ERollBlockInteractType InteractTypes(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return ERollBlockInteractType.Normal;
		}
		return (ERollBlockInteractType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TRollBlockLaunchMethod LaunchMethodType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return TRollBlockLaunchMethod.NONE;
		}
		return (TRollBlockLaunchMethod)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? LaunchMethod<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? CurrentDifficultyVarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CurrentDifficultyVarRefAsIConstVarRef()
	{
		return this.CurrentDifficultyVarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef CurrentDifficultyVarRefAsIGlobalVarRef()
	{
		return this.CurrentDifficultyVarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CurrentDifficultyVarRefAsIOtherVarRef()
	{
		return this.CurrentDifficultyVarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef CurrentDifficultyVarRefAsISelfVarRef()
	{
		return this.CurrentDifficultyVarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef CurrentDifficultyVarRefAsISystemVarRef()
	{
		return this.CurrentDifficultyVarRef<ISystemVarRef>().Value;
	}

	public TTable? AllDifficultyCountVarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef AllDifficultyCountVarRefAsIConstVarRef()
	{
		return this.AllDifficultyCountVarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef AllDifficultyCountVarRefAsIGlobalVarRef()
	{
		return this.AllDifficultyCountVarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef AllDifficultyCountVarRefAsIOtherVarRef()
	{
		return this.AllDifficultyCountVarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef AllDifficultyCountVarRefAsISelfVarRef()
	{
		return this.AllDifficultyCountVarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef AllDifficultyCountVarRefAsISystemVarRef()
	{
		return this.AllDifficultyCountVarRef<ISystemVarRef>().Value;
	}

	public IActionInfo? EnterActions(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ExitActions(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? CompleteActions(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
