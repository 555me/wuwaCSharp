using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RogueWeeklyBuffPool : IFlatbufferObject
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

	public int RelatedArtifactId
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

	public long BuffId
	{
		get
		{
			int num = __p.__offset(8);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public int PerIdsLength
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

	public int BuffType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BuffTriggerTagId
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

	public string BuffTriggerActionName
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffTagIdLength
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

	public int Quality
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BuffIcon
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ButtonIcon
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BuffDesc
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int BuffDescParamLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BuffDescSimple
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BuffName
	{
		get
		{
			int num = __p.__offset(32);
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

	public static RogueWeeklyBuffPool GetRootAsRogueWeeklyBuffPool(ByteBuffer _bb)
	{
		return GetRootAsRogueWeeklyBuffPool(_bb, default);
	}

	public static RogueWeeklyBuffPool GetRootAsRogueWeeklyBuffPool(ByteBuffer _bb, RogueWeeklyBuffPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RogueWeeklyBuffPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PerIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPerIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetPerIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetBuffTriggerActionNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBuffTriggerActionNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int BuffTagId(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBuffTagIdBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetBuffTagIdArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetBuffIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetButtonIconBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetButtonIconArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBuffDescArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string BuffDescParam(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBuffDescSimpleBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBuffDescSimpleArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuffNameBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetBuffNameArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public string[] BuffDescParam()
	{
		return BuffDescParamIter().ToArray();
	}

	public IEnumerable<string> BuffDescParamIter()
	{
		int length = BuffDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = BuffDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] BuffTagId()
	{
		return GetBuffTagIdArray();
	}

	public IEnumerable<int> BuffTagIdIter()
	{
		int length = BuffTagIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BuffTagId(i);
		}
	}

	public int[] PerIds()
	{
		return GetPerIdsArray();
	}

	public IEnumerable<int> PerIdsIter()
	{
		int length = PerIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return PerIds(i);
		}
	}
}
