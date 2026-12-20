using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiRearrangeData : IFlatbufferObject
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

	public TVarRef BoardCardType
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

	public TVarRef BoardPosType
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

	public static IBvbAiRearrangeData GetRootAsIBvbAiRearrangeData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiRearrangeData(_bb, default);
	}

	public static IBvbAiRearrangeData GetRootAsIBvbAiRearrangeData(ByteBuffer _bb, IBvbAiRearrangeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiRearrangeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCardAsIConstVarRef()
	{
		return this.BoardCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCardAsIGlobalVarRef()
	{
		return this.BoardCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCardAsIOtherVarRef()
	{
		return this.BoardCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCardAsISelfVarRef()
	{
		return this.BoardCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCardAsISystemVarRef()
	{
		return this.BoardCard<ISystemVarRef>().Value;
	}

	public TTable? BoardPos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardPosAsIConstVarRef()
	{
		return this.BoardPos<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardPosAsIGlobalVarRef()
	{
		return this.BoardPos<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardPosAsIOtherVarRef()
	{
		return this.BoardPos<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardPosAsISelfVarRef()
	{
		return this.BoardPos<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardPosAsISystemVarRef()
	{
		return this.BoardPos<ISystemVarRef>().Value;
	}
}
