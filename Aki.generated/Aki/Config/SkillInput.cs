using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillInput : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int InputArrayLength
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

	public int SkillArrayLength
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

	public int ImageArrayLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Description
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillInput GetRootAsSkillInput(ByteBuffer _bb)
	{
		return GetRootAsSkillInput(_bb, default);
	}

	public static SkillInput GetRootAsSkillInput(ByteBuffer _bb, SkillInput obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillInput __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string InputArray(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int SkillArray(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillArrayBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetSkillArrayArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public string ImageArray(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public string[] ImageArray()
	{
		return ImageArrayIter().ToArray();
	}

	public IEnumerable<string> ImageArrayIter()
	{
		int length = ImageArrayLength;
		for (int i = 0; i < length; i++)
		{
			string text = ImageArray(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] InputArray()
	{
		return InputArrayIter().ToArray();
	}

	public IEnumerable<string> InputArrayIter()
	{
		int length = InputArrayLength;
		for (int i = 0; i < length; i++)
		{
			string text = InputArray(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SkillArray()
	{
		return GetSkillArrayArray();
	}

	public IEnumerable<int> SkillArrayIter()
	{
		int length = SkillArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillArray(i);
		}
	}
}
