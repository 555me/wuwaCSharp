using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SkillTree : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ConsumeCache;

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

	public int NodeIndex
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

	public int NodeGroup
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

	public int ParentNodesLength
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

	public int NodeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Coordinate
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

	public int ConditionLength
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

	public int SkillId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillBranchIdsLength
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

	public int SkillBranchDescListLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string PropertyNodeTitle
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

	public string PropertyNodeDescribe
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

	public int PropertyNodeParamLength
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

	public string PropertyNodeIcon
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

	public int PropertyLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ConsumeLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UnLockCondition
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SkillTree GetRootAsSkillTree(ByteBuffer _bb)
	{
		return GetRootAsSkillTree(_bb, default);
	}

	public static SkillTree GetRootAsSkillTree(ByteBuffer _bb, SkillTree obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SkillTree __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ParentNodes(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetParentNodesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetParentNodesArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int Condition(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConditionBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetConditionArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int SkillBranchIds(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillBranchIdsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetSkillBranchIdsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public string SkillBranchDescList(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetPropertyNodeTitleBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetPropertyNodeTitleArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPropertyNodeDescribeBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetPropertyNodeDescribeArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string PropertyNodeParam(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetPropertyNodeIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetPropertyNodeIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public ConfigPropValue? Property(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(ConfigPropValue).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? Consume(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] Condition()
	{
		return GetConditionArray();
	}

	public IEnumerable<int> ConditionIter()
	{
		int length = ConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return Condition(i);
		}
	}

	public Dictionary<int, int> Consume()
	{
		return ConsumeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ConsumeIter()
	{
		int length = ConsumeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Consume(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] ParentNodes()
	{
		return GetParentNodesArray();
	}

	public IEnumerable<int> ParentNodesIter()
	{
		int length = ParentNodesLength;
		for (int i = 0; i < length; i++)
		{
			yield return ParentNodes(i);
		}
	}

	public ConfigPropValue[] Property()
	{
		return PropertyIter().ToArray();
	}

	public IEnumerable<ConfigPropValue> PropertyIter()
	{
		int length = PropertyLength;
		for (int i = 0; i < length; i++)
		{
			ConfigPropValue? configPropValue = Property(i);
			if (configPropValue.HasValue)
			{
				yield return configPropValue.Value;
			}
		}
	}

	public string[] PropertyNodeParam()
	{
		return PropertyNodeParamIter().ToArray();
	}

	public IEnumerable<string> PropertyNodeParamIter()
	{
		int length = PropertyNodeParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = PropertyNodeParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillBranchDescList()
	{
		return SkillBranchDescListIter().ToArray();
	}

	public IEnumerable<string> SkillBranchDescListIter()
	{
		int length = SkillBranchDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillBranchDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SkillBranchIds()
	{
		return GetSkillBranchIdsArray();
	}

	public IEnumerable<int> SkillBranchIdsIter()
	{
		int length = SkillBranchIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillBranchIds(i);
		}
	}

	public int? GetConsume(int key)
	{
		EnsureConsumeCacheIfNeeded();
		if (!ConsumeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureConsumeCacheIfNeeded()
	{
		if (ConsumeCache == null)
		{
			ConsumeCache = ConsumeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetConsumeFrozenDict()
	{
		EnsureConsumeCacheIfNeeded();
		return ConsumeCache;
	}
}
