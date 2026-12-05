using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SheriffQuestionCsv : IFlatbufferObject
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

	public string QuestionDesc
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

	public int EnterFlowStateIdLength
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

	public int NeedClueCount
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

	public int FailResultDescLength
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

	public int SoftPityCount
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

	public int SoftPityClueIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SheriffQuestionCsv GetRootAsSheriffQuestionCsv(ByteBuffer _bb)
	{
		return GetRootAsSheriffQuestionCsv(_bb, default);
	}

	public static SheriffQuestionCsv GetRootAsSheriffQuestionCsv(ByteBuffer _bb, SheriffQuestionCsv obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SheriffQuestionCsv __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetQuestionDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetQuestionDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public string EnterFlowStateId(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FailResultDesc(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int SoftPityClueIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSoftPityClueIdsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetSoftPityClueIdsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public string[] EnterFlowStateId()
	{
		return EnterFlowStateIdIter().ToArray();
	}

	public IEnumerable<string> EnterFlowStateIdIter()
	{
		int length = EnterFlowStateIdLength;
		for (int i = 0; i < length; i++)
		{
			string text = EnterFlowStateId(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] FailResultDesc()
	{
		return FailResultDescIter().ToArray();
	}

	public IEnumerable<string> FailResultDescIter()
	{
		int length = FailResultDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = FailResultDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SoftPityClueIds()
	{
		return GetSoftPityClueIdsArray();
	}

	public IEnumerable<int> SoftPityClueIdsIter()
	{
		int length = SoftPityClueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SoftPityClueIds(i);
		}
	}
}
