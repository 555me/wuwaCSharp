using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerMatchConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TEntityMatch EntityMatchType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TEntityMatch.NONE;
			}
			return (TEntityMatch)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityMatchCount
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITriggerMatchConfig GetRootAsITriggerMatchConfig(ByteBuffer _bb)
	{
		return GetRootAsITriggerMatchConfig(_bb, default);
	}

	public static ITriggerMatchConfig GetRootAsITriggerMatchConfig(ByteBuffer _bb, ITriggerMatchConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerMatchConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EntityMatch<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEntityMatchAllCharacter EntityMatchAsIEntityMatchAllCharacter()
	{
		return this.EntityMatch<IEntityMatchAllCharacter>().Value;
	}

	public IEntityMatchDynamic EntityMatchAsIEntityMatchDynamic()
	{
		return this.EntityMatch<IEntityMatchDynamic>().Value;
	}

	public IEntityMatchPlayer EntityMatchAsIEntityMatchPlayer()
	{
		return this.EntityMatch<IEntityMatchPlayer>().Value;
	}

	public IEntityMatchSpecificBp EntityMatchAsIEntityMatchSpecificBp()
	{
		return this.EntityMatch<IEntityMatchSpecificBp>().Value;
	}
}
