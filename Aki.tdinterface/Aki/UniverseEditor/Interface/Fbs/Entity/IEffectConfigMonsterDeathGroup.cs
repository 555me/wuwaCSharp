using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEffectConfigMonsterDeathGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectConfigType.Death;
			}
			return (EEffectConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EffectGroupLength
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

	public static IEffectConfigMonsterDeathGroup GetRootAsIEffectConfigMonsterDeathGroup(ByteBuffer _bb)
	{
		return GetRootAsIEffectConfigMonsterDeathGroup(_bb, default);
	}

	public static IEffectConfigMonsterDeathGroup GetRootAsIEffectConfigMonsterDeathGroup(ByteBuffer _bb, IEffectConfigMonsterDeathGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectConfigMonsterDeathGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMonsterTagDeathEffectData? EffectGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterTagDeathEffectData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
