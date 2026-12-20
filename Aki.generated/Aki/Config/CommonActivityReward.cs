using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct CommonActivityReward : IFlatbufferObject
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

	public int BpExpItemId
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

	public int BpGroup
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

	public int BpPreviewLimitRewardListLength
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

	public int LimitPreviewPicListLength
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

	public int BpPreviewRewardListLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PreviewPicListLength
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

	public int TaskGroup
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

	public int TaskGroupListLength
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

	public static CommonActivityReward GetRootAsCommonActivityReward(ByteBuffer _bb)
	{
		return GetRootAsCommonActivityReward(_bb, default);
	}

	public static CommonActivityReward GetRootAsCommonActivityReward(ByteBuffer _bb, CommonActivityReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public CommonActivityReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BpPreviewLimitRewardList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBpPreviewLimitRewardListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetBpPreviewLimitRewardListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public string LimitPreviewPicList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int BpPreviewRewardList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBpPreviewRewardListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetBpPreviewRewardListArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public string PreviewPicList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int TaskGroupList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTaskGroupListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetTaskGroupListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] BpPreviewLimitRewardList()
	{
		return GetBpPreviewLimitRewardListArray();
	}

	public IEnumerable<int> BpPreviewLimitRewardListIter()
	{
		int length = BpPreviewLimitRewardListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BpPreviewLimitRewardList(i);
		}
	}

	public int[] BpPreviewRewardList()
	{
		return GetBpPreviewRewardListArray();
	}

	public IEnumerable<int> BpPreviewRewardListIter()
	{
		int length = BpPreviewRewardListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BpPreviewRewardList(i);
		}
	}

	public string[] LimitPreviewPicList()
	{
		return LimitPreviewPicListIter().ToArray();
	}

	public IEnumerable<string> LimitPreviewPicListIter()
	{
		int length = LimitPreviewPicListLength;
		for (int i = 0; i < length; i++)
		{
			string text = LimitPreviewPicList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] PreviewPicList()
	{
		return PreviewPicListIter().ToArray();
	}

	public IEnumerable<string> PreviewPicListIter()
	{
		int length = PreviewPicListLength;
		for (int i = 0; i < length; i++)
		{
			string text = PreviewPicList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TaskGroupList()
	{
		return GetTaskGroupListArray();
	}

	public IEnumerable<int> TaskGroupListIter()
	{
		int length = TaskGroupListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TaskGroupList(i);
		}
	}
}
