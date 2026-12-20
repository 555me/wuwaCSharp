using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMpcEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectType.Effect;
			}
			return (EEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TPos2 Pos2Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPos2.NONE;
			}
			return (TPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ParamsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IPlayMpcEffect GetRootAsIPlayMpcEffect(ByteBuffer _bb)
	{
		return GetRootAsIPlayMpcEffect(_bb, default);
	}

	public static IPlayMpcEffect GetRootAsIPlayMpcEffect(ByteBuffer _bb, IPlayMpcEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMpcEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pos2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAbsolutePos2 Pos2AsIAbsolutePos2()
	{
		return this.Pos2<IAbsolutePos2>().Value;
	}

	public IEntityPos2 Pos2AsIEntityPos2()
	{
		return this.Pos2<IEntityPos2>().Value;
	}

	public IPlayerPos2 Pos2AsIPlayerPos2()
	{
		return this.Pos2<IPlayerPos2>().Value;
	}

	public IEffectPlayerPos2 Pos2AsIEffectPlayerPos2()
	{
		return this.Pos2<IEffectPlayerPos2>().Value;
	}

	public IEffectEntityPos2 Pos2AsIEffectEntityPos2()
	{
		return this.Pos2<IEffectEntityPos2>().Value;
	}

	public IPostProcessVolumeCenterPosition? Params(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IPostProcessVolumeCenterPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
