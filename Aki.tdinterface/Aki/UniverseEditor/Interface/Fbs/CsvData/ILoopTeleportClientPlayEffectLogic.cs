using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ILoopTeleportClientPlayEffectLogic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELoopTeleportClientLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELoopTeleportClientLogicType.PlayEffect;
			}
			return (ELoopTeleportClientLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLoopTeleportClientPlayEffect EffectConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TLoopTeleportClientPlayEffect.NONE;
			}
			return (TLoopTeleportClientPlayEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILoopTeleportClientPlayEffectLogic GetRootAsILoopTeleportClientPlayEffectLogic(ByteBuffer _bb)
	{
		return GetRootAsILoopTeleportClientPlayEffectLogic(_bb, default);
	}

	public static ILoopTeleportClientPlayEffectLogic GetRootAsILoopTeleportClientPlayEffectLogic(ByteBuffer _bb, ILoopTeleportClientPlayEffectLogic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopTeleportClientPlayEffectLogic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EffectConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILoopTeleportClientMpcEffect EffectConfigAsILoopTeleportClientMpcEffect()
	{
		return this.EffectConfig<ILoopTeleportClientMpcEffect>().Value;
	}

	public ILoopTeleportClientScreenEffect EffectConfigAsILoopTeleportClientScreenEffect()
	{
		return this.EffectConfig<ILoopTeleportClientScreenEffect>().Value;
	}
}
