using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestSwapData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef BoardCard1StoredType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef BoardCard2StoredType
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

	public static IBvbAiGetBestSwapData GetRootAsIBvbAiGetBestSwapData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestSwapData(_bb, default);
	}

	public static IBvbAiGetBestSwapData GetRootAsIBvbAiGetBestSwapData(ByteBuffer _bb, IBvbAiGetBestSwapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestSwapData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard1Stored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard1StoredAsIConstVarRef()
	{
		return this.BoardCard1Stored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard1StoredAsIGlobalVarRef()
	{
		return this.BoardCard1Stored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard1StoredAsIOtherVarRef()
	{
		return this.BoardCard1Stored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard1StoredAsISelfVarRef()
	{
		return this.BoardCard1Stored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard1StoredAsISystemVarRef()
	{
		return this.BoardCard1Stored<ISystemVarRef>().Value;
	}

	public TTable? BoardCard2Stored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard2StoredAsIConstVarRef()
	{
		return this.BoardCard2Stored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard2StoredAsIGlobalVarRef()
	{
		return this.BoardCard2Stored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard2StoredAsIOtherVarRef()
	{
		return this.BoardCard2Stored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard2StoredAsISelfVarRef()
	{
		return this.BoardCard2Stored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard2StoredAsISystemVarRef()
	{
		return this.BoardCard2Stored<ISystemVarRef>().Value;
	}
}
