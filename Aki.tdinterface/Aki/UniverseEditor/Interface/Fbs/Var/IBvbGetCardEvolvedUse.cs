using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbGetCardEvolvedUse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef CardType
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

	public static IBvbGetCardEvolvedUse GetRootAsIBvbGetCardEvolvedUse(ByteBuffer _bb)
	{
		return GetRootAsIBvbGetCardEvolvedUse(_bb, default);
	}

	public static IBvbGetCardEvolvedUse GetRootAsIBvbGetCardEvolvedUse(ByteBuffer _bb, IBvbGetCardEvolvedUse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbGetCardEvolvedUse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Card<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CardAsIConstVarRef()
	{
		return this.Card<IConstVarRef>().Value;
	}

	public IGlobalVarRef CardAsIGlobalVarRef()
	{
		return this.Card<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CardAsIOtherVarRef()
	{
		return this.Card<IOtherVarRef>().Value;
	}

	public ISelfVarRef CardAsISelfVarRef()
	{
		return this.Card<ISelfVarRef>().Value;
	}

	public ISystemVarRef CardAsISystemVarRef()
	{
		return this.Card<ISystemVarRef>().Value;
	}
}
