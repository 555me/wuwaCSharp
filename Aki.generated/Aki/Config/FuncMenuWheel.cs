using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FuncMenuWheel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FuncId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FuncName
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

	public string FuncMenuIconPath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FuncMenuSequence
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool AutoEquip
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int UnlockCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInAssembly
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FuncMenuWheel GetRootAsFuncMenuWheel(ByteBuffer _bb)
	{
		return GetRootAsFuncMenuWheel(_bb, default);
	}

	public static FuncMenuWheel GetRootAsFuncMenuWheel(ByteBuffer _bb, FuncMenuWheel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FuncMenuWheel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFuncNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetFuncNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFuncMenuIconPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFuncMenuIconPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}
}
