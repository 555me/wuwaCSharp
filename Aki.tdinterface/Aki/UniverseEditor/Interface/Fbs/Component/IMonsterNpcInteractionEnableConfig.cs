using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterNpcInteractionEnableConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InteractionsTypeLength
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

	public int InteractionsLength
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

	public static IMonsterNpcInteractionEnableConfig GetRootAsIMonsterNpcInteractionEnableConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterNpcInteractionEnableConfig(_bb, default);
	}

	public static IMonsterNpcInteractionEnableConfig GetRootAsIMonsterNpcInteractionEnableConfig(ByteBuffer _bb, IMonsterNpcInteractionEnableConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterNpcInteractionEnableConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMonsterNpcInteractionConfig InteractionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TMonsterNpcInteractionConfig.NONE;
		}
		return (TMonsterNpcInteractionConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Interactions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
