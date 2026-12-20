using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiDiscardData : IFlatbufferObject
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

	public TVarRef ReserveHandCardType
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

	public EDiscardStrategy Strategy
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDiscardStrategy.LowestScore;
			}
			return (EDiscardStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IBvbAiDiscardData GetRootAsIBvbAiDiscardData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiDiscardData(_bb, default);
	}

	public static IBvbAiDiscardData GetRootAsIBvbAiDiscardData(ByteBuffer _bb, IBvbAiDiscardData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiDiscardData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReserveHandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReserveHandCardAsIConstVarRef()
	{
		return this.ReserveHandCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReserveHandCardAsIGlobalVarRef()
	{
		return this.ReserveHandCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReserveHandCardAsIOtherVarRef()
	{
		return this.ReserveHandCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReserveHandCardAsISelfVarRef()
	{
		return this.ReserveHandCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReserveHandCardAsISystemVarRef()
	{
		return this.ReserveHandCard<ISystemVarRef>().Value;
	}
}
