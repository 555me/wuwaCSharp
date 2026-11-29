using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PassiveSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long Id
	{
		get
		{
			int num = __p.__offset(4);
			return (long)((num != 0) ? __p.bb.GetDouble(num + __p.bb_pos) : 0.0);
		}
	}

	public string SkillDesc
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

	public float CDTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CdThreshold
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return -1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ShareGroupId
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

	public int MaxCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsShareAllCdSkill
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDefaultActivated
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TriggerType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ExecuteType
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

	public int TriggerPresetLength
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

	public string TriggerParams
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

	public string TriggerFormula
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubSkillActionLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string InstigatorType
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

	public int ActionBaseProbability
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SkillAction
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkillActionParamsLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ActionScriptParams
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SkillActionScript
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ActionExecuteFlag
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CDType
	{
		get
		{
			int num = __p.__offset(46);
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

	public static PassiveSkill GetRootAsPassiveSkill(ByteBuffer _bb)
	{
		return GetRootAsPassiveSkill(_bb, default);
	}

	public static PassiveSkill GetRootAsPassiveSkill(ByteBuffer _bb, PassiveSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PassiveSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSkillDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTriggerTypeBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetTriggerTypeArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public string TriggerPreset(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTriggerParamsBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTriggerParamsArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTriggerFormulaBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTriggerFormulaArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public long SubSkillAction(int j)
	{
		int num = __p.__offset(30);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetSubSkillActionBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(30, 8));
	}

	public long[] GetSubSkillActionArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(30) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetInstigatorTypeBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetInstigatorTypeArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillActionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetSkillActionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public string SkillActionParams(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetActionScriptParamsBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetActionScriptParamsArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillActionScriptBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetSkillActionScriptArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCDTypeBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetCDTypeArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public string[] SkillActionParams()
	{
		return SkillActionParamsIter().ToArray();
	}

	public IEnumerable<string> SkillActionParamsIter()
	{
		int length = SkillActionParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillActionParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public long[] SubSkillAction()
	{
		return GetSubSkillActionArray();
	}

	public IEnumerable<long> SubSkillActionIter()
	{
		int length = SubSkillActionLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubSkillAction(i);
		}
	}

	public string[] TriggerPreset()
	{
		return TriggerPresetIter().ToArray();
	}

	public IEnumerable<string> TriggerPresetIter()
	{
		int length = TriggerPresetLength;
		for (int i = 0; i < length; i++)
		{
			string text = TriggerPreset(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
