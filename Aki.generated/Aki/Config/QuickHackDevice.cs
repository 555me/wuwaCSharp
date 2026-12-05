using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct QuickHackDevice : IFlatbufferObject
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

	public int SkillIdsLength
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

	public bool RefreshSkillListByTarget
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TargetSelectType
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

	public int TargetSelectMaxDistance
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 2000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TargetScreenRadius
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OnScreenTargetGameplayCueIdsLength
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

	public int TargetGameplayCueIdsLength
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

	public string OnScreenTargetTag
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

	public string SelectTargetTag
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

	public int RamResourceType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RamResourceParam
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TimeScaleMode
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TimeScaleDuration
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float TimeDilation
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool FirstPersonCamera
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DurationLimit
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

	public int UiType
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SkillEffectiveTargetSize
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool UseTargetHighlightCondition
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OpenMonsterHackMark
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static QuickHackDevice GetRootAsQuickHackDevice(ByteBuffer _bb)
	{
		return GetRootAsQuickHackDevice(_bb, default);
	}

	public static QuickHackDevice GetRootAsQuickHackDevice(ByteBuffer _bb, QuickHackDevice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuickHackDevice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SkillIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkillIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetSkillIdsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public long OnScreenTargetGameplayCueIds(int j)
	{
		int num = __p.__offset(16);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetOnScreenTargetGameplayCueIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(16, 8));
	}

	public long[] GetOnScreenTargetGameplayCueIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(16) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long TargetGameplayCueIds(int j)
	{
		int num = __p.__offset(18);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetTargetGameplayCueIdsBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(18, 8));
	}

	public long[] GetTargetGameplayCueIdsArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(18) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetOnScreenTargetTagBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetOnScreenTargetTagArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSelectTargetTagBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSelectTargetTagArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public long[] OnScreenTargetGameplayCueIds()
	{
		return GetOnScreenTargetGameplayCueIdsArray();
	}

	public IEnumerable<long> OnScreenTargetGameplayCueIdsIter()
	{
		int length = OnScreenTargetGameplayCueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return OnScreenTargetGameplayCueIds(i);
		}
	}

	public int[] SkillIds()
	{
		return GetSkillIdsArray();
	}

	public IEnumerable<int> SkillIdsIter()
	{
		int length = SkillIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkillIds(i);
		}
	}

	public long[] TargetGameplayCueIds()
	{
		return GetTargetGameplayCueIdsArray();
	}

	public IEnumerable<long> TargetGameplayCueIdsIter()
	{
		int length = TargetGameplayCueIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetGameplayCueIds(i);
		}
	}
}
