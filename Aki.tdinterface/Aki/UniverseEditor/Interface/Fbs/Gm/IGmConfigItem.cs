using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmConfigItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CnName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EGmType GmType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGmType.Quest;
			}
			return (EGmType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGmSubType GmSubType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGmSubType.Process;
			}
			return (EGmSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TParseType ParseType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TParseType.Client;
			}
			return (TParseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Code
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool Hide
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGmConfigItem GetRootAsIGmConfigItem(ByteBuffer _bb)
	{
		return GetRootAsIGmConfigItem(_bb, default);
	}

	public static IGmConfigItem GetRootAsIGmConfigItem(ByteBuffer _bb, IGmConfigItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmConfigItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
