using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiSwapData : IFlatbufferObject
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

	public TVarRef BoardCard1Type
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

	public TVarRef BoardCard2Type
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

	public static IBvbAiSwapData GetRootAsIBvbAiSwapData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiSwapData(_bb, default);
	}

	public static IBvbAiSwapData GetRootAsIBvbAiSwapData(ByteBuffer _bb, IBvbAiSwapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiSwapData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard1AsIConstVarRef()
	{
		return this.BoardCard1<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard1AsIGlobalVarRef()
	{
		return this.BoardCard1<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard1AsIOtherVarRef()
	{
		return this.BoardCard1<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard1AsISelfVarRef()
	{
		return this.BoardCard1<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard1AsISystemVarRef()
	{
		return this.BoardCard1<ISystemVarRef>().Value;
	}

	public TTable? BoardCard2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard2AsIConstVarRef()
	{
		return this.BoardCard2<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard2AsIGlobalVarRef()
	{
		return this.BoardCard2<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard2AsIOtherVarRef()
	{
		return this.BoardCard2<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard2AsISelfVarRef()
	{
		return this.BoardCard2<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard2AsISystemVarRef()
	{
		return this.BoardCard2<ISystemVarRef>().Value;
	}
}
