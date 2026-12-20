using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct Record_ESystemModuleName_ISystemVarDefines : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemModuleName Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemModuleName.Common;
			}
			return (ESystemModuleName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ValuesLength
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

	public static Record_ESystemModuleName_ISystemVarDefines GetRootAsRecord_ESystemModuleName_ISystemVarDefines(ByteBuffer _bb)
	{
		return GetRootAsRecord_ESystemModuleName_ISystemVarDefines(_bb, default);
	}

	public static Record_ESystemModuleName_ISystemVarDefines GetRootAsRecord_ESystemModuleName_ISystemVarDefines(ByteBuffer _bb, Record_ESystemModuleName_ISystemVarDefines obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_ESystemModuleName_ISystemVarDefines __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISystemVarDefine? Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISystemVarDefine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
