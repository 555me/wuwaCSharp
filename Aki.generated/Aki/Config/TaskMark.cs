using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TaskMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MarkId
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

	public int QuestId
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

	public string MarkPic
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

	public string MarkAcceptablePic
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

	public string NpcTaskIcon
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int IconDistant
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 20000;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string TrackTextStartEffectColor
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

	public int ShowRangeLength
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

	public int ShowPriority
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float Scale
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FxScale
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string MarkRingPic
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

	public string MarkIcon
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

	public string RingColor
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

	public string SmallHaloColor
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

	public string LargeHaloColor
	{
		get
		{
			int num = __p.__offset(34);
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

	public static TaskMark GetRootAsTaskMark(ByteBuffer _bb)
	{
		return GetRootAsTaskMark(_bb, default);
	}

	public static TaskMark GetRootAsTaskMark(ByteBuffer _bb, TaskMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TaskMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkPicBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMarkPicArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMarkAcceptablePicBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMarkAcceptablePicArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNpcTaskIconBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNpcTaskIconArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTrackTextStartEffectColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTrackTextStartEffectColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int ShowRange(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowRangeBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetShowRangeArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetMarkRingPicBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetMarkRingPicArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMarkIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetMarkIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRingColorBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetRingColorArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallHaloColorBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSmallHaloColorArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLargeHaloColorBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetLargeHaloColorArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public int[] ShowRange()
	{
		return GetShowRangeArray();
	}

	public IEnumerable<int> ShowRangeIter()
	{
		int length = ShowRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowRange(i);
		}
	}
}
