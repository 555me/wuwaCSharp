using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoleMorphAudioRules : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MorphId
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

	public string EnterMorphSwitch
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

	public string ExitMorphEvent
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

	public int IgnoredTypeListLength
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

	public int IgnoredEventListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleMorphAudioRules GetRootAsRoleMorphAudioRules(ByteBuffer _bb)
	{
		return GetRootAsRoleMorphAudioRules(_bb, default);
	}

	public static RoleMorphAudioRules GetRootAsRoleMorphAudioRules(ByteBuffer _bb, RoleMorphAudioRules obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleMorphAudioRules __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEnterMorphSwitchBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEnterMorphSwitchArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetExitMorphEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetExitMorphEventArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int IgnoredTypeList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIgnoredTypeListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetIgnoredTypeListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public string IgnoredEventList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] IgnoredEventList()
	{
		return IgnoredEventListIter().ToArray();
	}

	public IEnumerable<string> IgnoredEventListIter()
	{
		int length = IgnoredEventListLength;
		for (int i = 0; i < length; i++)
		{
			string text = IgnoredEventList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] IgnoredTypeList()
	{
		return GetIgnoredTypeListArray();
	}

	public IEnumerable<int> IgnoredTypeListIter()
	{
		int length = IgnoredTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return IgnoredTypeList(i);
		}
	}
}
