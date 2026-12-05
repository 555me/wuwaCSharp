using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillDescribeStruct : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Title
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

	public string Content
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillDescribeStruct GetRootAsSkillDescribeStruct(ByteBuffer _bb)
	{
		return GetRootAsSkillDescribeStruct(_bb, default);
	}

	public static SkillDescribeStruct GetRootAsSkillDescribeStruct(ByteBuffer _bb, SkillDescribeStruct obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillDescribeStruct __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}
}
