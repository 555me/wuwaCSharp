using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FormationMotion : IFlatbufferObject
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

	public int RoleId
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

	public int SkinId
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

	public int Position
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

	public Vector? FocusPos
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? Offset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? OffsetRotation
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int OffsetTopUILength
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

	public int OffsetBottomUILength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FormationMotion GetRootAsFormationMotion(ByteBuffer _bb)
	{
		return GetRootAsFormationMotion(_bb, default);
	}

	public static FormationMotion GetRootAsFormationMotion(ByteBuffer _bb, FormationMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FormationMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int OffsetTopUI(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOffsetTopUIBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetOffsetTopUIArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int OffsetBottomUI(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOffsetBottomUIBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetOffsetBottomUIArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] OffsetBottomUI()
	{
		return GetOffsetBottomUIArray();
	}

	public IEnumerable<int> OffsetBottomUIIter()
	{
		int length = OffsetBottomUILength;
		for (int i = 0; i < length; i++)
		{
			yield return OffsetBottomUI(i);
		}
	}

	public int[] OffsetTopUI()
	{
		return GetOffsetTopUIArray();
	}

	public IEnumerable<int> OffsetTopUIIter()
	{
		int length = OffsetTopUILength;
		for (int i = 0; i < length; i++)
		{
			yield return OffsetTopUI(i);
		}
	}
}
