using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InstanceTrialRoleConfig : IFlatbufferObject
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

	public int MaleFormationLength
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

	public int FemaleFormationLength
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

	public int MaleDelayFormationLength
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

	public int FemaleDelayFormationLength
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

	public bool OnlyTrial
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AutoChange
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

	public bool ShowInEntrance
	{
		get
		{
			int num = __p.__offset(18);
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

	public static InstanceTrialRoleConfig GetRootAsInstanceTrialRoleConfig(ByteBuffer _bb)
	{
		return GetRootAsInstanceTrialRoleConfig(_bb, default);
	}

	public static InstanceTrialRoleConfig GetRootAsInstanceTrialRoleConfig(ByteBuffer _bb, InstanceTrialRoleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InstanceTrialRoleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MaleFormation(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMaleFormationBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetMaleFormationArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int FemaleFormation(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFemaleFormationBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetFemaleFormationArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int MaleDelayFormation(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMaleDelayFormationBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMaleDelayFormationArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int FemaleDelayFormation(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFemaleDelayFormationBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetFemaleDelayFormationArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int[] FemaleDelayFormation()
	{
		return GetFemaleDelayFormationArray();
	}

	public IEnumerable<int> FemaleDelayFormationIter()
	{
		int length = FemaleDelayFormationLength;
		for (int i = 0; i < length; i++)
		{
			yield return FemaleDelayFormation(i);
		}
	}

	public int[] FemaleFormation()
	{
		return GetFemaleFormationArray();
	}

	public IEnumerable<int> FemaleFormationIter()
	{
		int length = FemaleFormationLength;
		for (int i = 0; i < length; i++)
		{
			yield return FemaleFormation(i);
		}
	}

	public int[] MaleDelayFormation()
	{
		return GetMaleDelayFormationArray();
	}

	public IEnumerable<int> MaleDelayFormationIter()
	{
		int length = MaleDelayFormationLength;
		for (int i = 0; i < length; i++)
		{
			yield return MaleDelayFormation(i);
		}
	}

	public int[] MaleFormation()
	{
		return GetMaleFormationArray();
	}

	public IEnumerable<int> MaleFormationIter()
	{
		int length = MaleFormationLength;
		for (int i = 0; i < length; i++)
		{
			yield return MaleFormation(i);
		}
	}
}
