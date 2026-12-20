using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestRearrangeData : IFlatbufferObject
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

	public TVarRef BoardCardStoredType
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

	public TVarRef BoardPosStoredType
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

	public static IBvbAiGetBestRearrangeData GetRootAsIBvbAiGetBestRearrangeData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestRearrangeData(_bb, default);
	}

	public static IBvbAiGetBestRearrangeData GetRootAsIBvbAiGetBestRearrangeData(ByteBuffer _bb, IBvbAiGetBestRearrangeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestRearrangeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCardStored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCardStoredAsIConstVarRef()
	{
		return this.BoardCardStored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCardStoredAsIGlobalVarRef()
	{
		return this.BoardCardStored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCardStoredAsIOtherVarRef()
	{
		return this.BoardCardStored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCardStoredAsISelfVarRef()
	{
		return this.BoardCardStored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCardStoredAsISystemVarRef()
	{
		return this.BoardCardStored<ISystemVarRef>().Value;
	}

	public TTable? BoardPosStored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardPosStoredAsIConstVarRef()
	{
		return this.BoardPosStored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardPosStoredAsIGlobalVarRef()
	{
		return this.BoardPosStored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardPosStoredAsIOtherVarRef()
	{
		return this.BoardPosStored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardPosStoredAsISelfVarRef()
	{
		return this.BoardPosStored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardPosStoredAsISystemVarRef()
	{
		return this.BoardPosStored<ISystemVarRef>().Value;
	}
}
