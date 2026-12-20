using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableLevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigsLength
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

	public EPlayerType TargetPlayer
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerType.P1;
			}
			return (EPlayerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnableLevelPlay GetRootAsIEnableLevelPlay(ByteBuffer _bb)
	{
		return GetRootAsIEnableLevelPlay(_bb, default);
	}

	public static IEnableLevelPlay GetRootAsIEnableLevelPlay(ByteBuffer _bb, IEnableLevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableLevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEnableLevelPlayConfig? Configs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEnableLevelPlayConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
