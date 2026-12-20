using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct TCsvEffectConfigData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IEffectConfigBase_Union DataType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IEffectConfigBase_Union.NONE;
			}
			return (IEffectConfigBase_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static TCsvEffectConfigData GetRootAsTCsvEffectConfigData(ByteBuffer _bb)
	{
		return GetRootAsTCsvEffectConfigData(_bb, default);
	}

	public static TCsvEffectConfigData GetRootAsTCsvEffectConfigData(ByteBuffer _bb, TCsvEffectConfigData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvEffectConfigData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Data<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEffectConfigBase DataAsIEffectConfigBase()
	{
		return this.Data<IEffectConfigBase>().Value;
	}

	public IEffectConfigMonsterDeath DataAsIEffectConfigMonsterDeath()
	{
		return this.Data<IEffectConfigMonsterDeath>().Value;
	}

	public IEffectConfigMonsterDeathGroup DataAsIEffectConfigMonsterDeathGroup()
	{
		return this.Data<IEffectConfigMonsterDeathGroup>().Value;
	}
}
