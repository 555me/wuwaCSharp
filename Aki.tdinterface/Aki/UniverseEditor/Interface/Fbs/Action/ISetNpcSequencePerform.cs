using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetNpcSequencePerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformType.HandInHand;
			}
			return (ENpcGroupPerformType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Sequence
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

	public int PlaySettingsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public INpcGroupSequenceStaticEntityBinding? Binding
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(INpcGroupSequenceStaticEntityBinding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int BlendOutAnimLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetNpcSequencePerform GetRootAsISetNpcSequencePerform(ByteBuffer _bb)
	{
		return GetRootAsISetNpcSequencePerform(_bb, default);
	}

	public static ISetNpcSequencePerform GetRootAsISetNpcSequencePerform(ByteBuffer _bb, ISetNpcSequencePerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetNpcSequencePerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcGroupSequencePlaySetting? PlaySettings(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(INpcGroupSequencePlaySetting).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public INpcGroupSequenceBlendAnim? BlendOutAnim(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(INpcGroupSequenceBlendAnim).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
