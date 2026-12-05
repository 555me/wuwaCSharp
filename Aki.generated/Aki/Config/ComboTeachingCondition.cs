using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ComboTeachingCondition : IFlatbufferObject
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

	public int CompleteCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CompleteDelay
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CompleteParam
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FailedConditionLength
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

	public int FailDelay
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

	public int FailedParamLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemoveBuffLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RemoveBulletLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SummonPos
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SummonRemoveBuffLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SummonAddBuffLength
	{
		get
		{
			int num = __p.__offset(26);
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

	public static ComboTeachingCondition GetRootAsComboTeachingCondition(ByteBuffer _bb)
	{
		return GetRootAsComboTeachingCondition(_bb, default);
	}

	public static ComboTeachingCondition GetRootAsComboTeachingCondition(ByteBuffer _bb, ComboTeachingCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ComboTeachingCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCompleteParamBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCompleteParamArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int FailedCondition(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFailedConditionBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetFailedConditionArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public string FailedParam(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int RemoveBuff(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRemoveBuffBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetRemoveBuffArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public string RemoveBullet(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int SummonRemoveBuff(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSummonRemoveBuffBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSummonRemoveBuffArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int SummonAddBuff(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSummonAddBuffBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetSummonAddBuffArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int[] FailedCondition()
	{
		return GetFailedConditionArray();
	}

	public IEnumerable<int> FailedConditionIter()
	{
		int length = FailedConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return FailedCondition(i);
		}
	}

	public string[] FailedParam()
	{
		return FailedParamIter().ToArray();
	}

	public IEnumerable<string> FailedParamIter()
	{
		int length = FailedParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = FailedParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] RemoveBuff()
	{
		return GetRemoveBuffArray();
	}

	public IEnumerable<int> RemoveBuffIter()
	{
		int length = RemoveBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return RemoveBuff(i);
		}
	}

	public string[] RemoveBullet()
	{
		return RemoveBulletIter().ToArray();
	}

	public IEnumerable<string> RemoveBulletIter()
	{
		int length = RemoveBulletLength;
		for (int i = 0; i < length; i++)
		{
			string text = RemoveBullet(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SummonAddBuff()
	{
		return GetSummonAddBuffArray();
	}

	public IEnumerable<int> SummonAddBuffIter()
	{
		int length = SummonAddBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return SummonAddBuff(i);
		}
	}

	public int[] SummonRemoveBuff()
	{
		return GetSummonRemoveBuffArray();
	}

	public IEnumerable<int> SummonRemoveBuffIter()
	{
		int length = SummonRemoveBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return SummonRemoveBuff(i);
		}
	}
}
