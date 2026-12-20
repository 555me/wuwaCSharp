using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConfigsLength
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

	public static IEnergyFishParams GetRootAsIEnergyFishParams(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishParams(_bb, default);
	}

	public static IEnergyFishParams GetRootAsIEnergyFishParams(ByteBuffer _bb, IEnergyFishParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEnergyFishStateConfig? Configs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEnergyFishStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
