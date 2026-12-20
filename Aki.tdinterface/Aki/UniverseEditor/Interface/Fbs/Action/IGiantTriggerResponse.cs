using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGiantTriggerResponse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResponseFunctionsTypeLength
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

	public int ResponseFunctionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IGiantTriggerResponse GetRootAsIGiantTriggerResponse(ByteBuffer _bb)
	{
		return GetRootAsIGiantTriggerResponse(_bb, default);
	}

	public static IGiantTriggerResponse GetRootAsIGiantTriggerResponse(ByteBuffer _bb, IGiantTriggerResponse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantTriggerResponse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TGiantResponseFunction ResponseFunctionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TGiantResponseFunction.NONE;
		}
		return (TGiantResponseFunction)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? ResponseFunctions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
