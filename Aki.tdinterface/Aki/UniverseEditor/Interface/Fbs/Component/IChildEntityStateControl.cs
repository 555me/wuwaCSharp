using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChildEntityStateControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETemplateEntityGroupType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETemplateEntityGroupType.None;
			}
			return (ETemplateEntityGroupType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string InitState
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

	public int OnChildStateChangedConfigsLength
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

	public static IChildEntityStateControl GetRootAsIChildEntityStateControl(ByteBuffer _bb)
	{
		return GetRootAsIChildEntityStateControl(_bb, default);
	}

	public static IChildEntityStateControl GetRootAsIChildEntityStateControl(ByteBuffer _bb, IChildEntityStateControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildEntityStateControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IChildStateChangedConfig? OnChildStateChangedConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IChildStateChangedConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
