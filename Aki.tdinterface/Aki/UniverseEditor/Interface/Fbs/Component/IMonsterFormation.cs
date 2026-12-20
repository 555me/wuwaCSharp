using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterFormation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FormationPosConfigLength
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

	public static IMonsterFormation GetRootAsIMonsterFormation(ByteBuffer _bb)
	{
		return GetRootAsIMonsterFormation(_bb, default);
	}

	public static IMonsterFormation GetRootAsIMonsterFormation(ByteBuffer _bb, IMonsterFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EMonsterMatchType FormationPosConfig(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EMonsterMatchType.Normal;
		}
		return (EMonsterMatchType)__p.bb.Get(__p.__vector(num) + j);
	}
}
