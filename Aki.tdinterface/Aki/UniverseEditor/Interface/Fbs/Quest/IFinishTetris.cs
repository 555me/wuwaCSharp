using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishTetris : IFlatbufferObject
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

	public int OriginPosEntityId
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

	public TTetrisPlayMode PlayModeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTetrisPlayMode.NONE;
			}
			return (TTetrisPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETetrisDirection Direction
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ETetrisDirection.UpDown;
			}
			return (ETetrisDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float PrepareTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FallSpeed
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ITetrisIndexedBoard? PresetBlocks
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(ITetrisIndexedBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AvailableCombineBlocksLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TVarRef IsSuccessVarType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef IsInitializedVarType
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFinishTetris GetRootAsIFinishTetris(ByteBuffer _bb)
	{
		return GetRootAsIFinishTetris(_bb, default);
	}

	public static IFinishTetris GetRootAsIFinishTetris(ByteBuffer _bb, IFinishTetris obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishTetris __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PlayMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITetrisPlayModeEndless PlayModeAsITetrisPlayModeEndless()
	{
		return this.PlayMode<ITetrisPlayModeEndless>().Value;
	}

	public ITetrisPlayModeMainLine PlayModeAsITetrisPlayModeMainLine()
	{
		return this.PlayMode<ITetrisPlayModeMainLine>().Value;
	}

	public ITetrisPlayModeNormal PlayModeAsITetrisPlayModeNormal()
	{
		return this.PlayMode<ITetrisPlayModeNormal>().Value;
	}

	public string AvailableCombineBlocks(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public TTable? IsSuccessVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsSuccessVarAsIConstVarRef()
	{
		return this.IsSuccessVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsSuccessVarAsIGlobalVarRef()
	{
		return this.IsSuccessVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsSuccessVarAsIOtherVarRef()
	{
		return this.IsSuccessVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsSuccessVarAsISelfVarRef()
	{
		return this.IsSuccessVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsSuccessVarAsISystemVarRef()
	{
		return this.IsSuccessVar<ISystemVarRef>().Value;
	}

	public TTable? IsInitializedVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsInitializedVarAsIConstVarRef()
	{
		return this.IsInitializedVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsInitializedVarAsIGlobalVarRef()
	{
		return this.IsInitializedVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsInitializedVarAsIOtherVarRef()
	{
		return this.IsInitializedVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsInitializedVarAsISelfVarRef()
	{
		return this.IsInitializedVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsInitializedVarAsISystemVarRef()
	{
		return this.IsInitializedVar<ISystemVarRef>().Value;
	}
}
