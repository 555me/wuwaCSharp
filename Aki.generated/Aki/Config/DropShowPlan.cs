using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DropShowPlan : IFlatbufferObject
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

	public int ForceLength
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

	public int AngleLength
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

	public int VerticalAngleLength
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

	public int ShowBg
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

	public int ShowTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 3000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShowCout
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 7;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Adsorption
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DropShowPlan GetRootAsDropShowPlan(ByteBuffer _bb)
	{
		return GetRootAsDropShowPlan(_bb, default);
	}

	public static DropShowPlan GetRootAsDropShowPlan(ByteBuffer _bb, DropShowPlan obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DropShowPlan __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Force(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetForceBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetForceArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int Angle(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAngleBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetAngleArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int VerticalAngle(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVerticalAngleBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetVerticalAngleArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] Angle()
	{
		return GetAngleArray();
	}

	public IEnumerable<int> AngleIter()
	{
		int length = AngleLength;
		for (int i = 0; i < length; i++)
		{
			yield return Angle(i);
		}
	}

	public int[] Force()
	{
		return GetForceArray();
	}

	public IEnumerable<int> ForceIter()
	{
		int length = ForceLength;
		for (int i = 0; i < length; i++)
		{
			yield return Force(i);
		}
	}

	public int[] VerticalAngle()
	{
		return GetVerticalAngleArray();
	}

	public IEnumerable<int> VerticalAngleIter()
	{
		int length = VerticalAngleLength;
		for (int i = 0; i < length; i++)
		{
			yield return VerticalAngle(i);
		}
	}
}
