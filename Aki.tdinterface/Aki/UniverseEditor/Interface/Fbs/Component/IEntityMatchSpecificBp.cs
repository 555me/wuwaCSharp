using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatchSpecificBp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMatchType.Player;
			}
			return (EEntityMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpecificBpListLength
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

	public static IEntityMatchSpecificBp GetRootAsIEntityMatchSpecificBp(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatchSpecificBp(_bb, default);
	}

	public static IEntityMatchSpecificBp GetRootAsIEntityMatchSpecificBp(ByteBuffer _bb, IEntityMatchSpecificBp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatchSpecificBp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string SpecificBpList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
