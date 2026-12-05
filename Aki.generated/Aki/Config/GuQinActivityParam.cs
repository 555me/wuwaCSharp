using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GuQinActivityParam : IFlatbufferObject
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

	public int RecommendQuestId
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

	public int RecommendQuestLinkListLength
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

	public string RecommendQuestLabel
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

	public int MaleMontagePathsLength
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

	public int FemaleMontagePathsLength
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

	public string UiCameraId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GuQinActivityParam GetRootAsGuQinActivityParam(ByteBuffer _bb)
	{
		return GetRootAsGuQinActivityParam(_bb, default);
	}

	public static GuQinActivityParam GetRootAsGuQinActivityParam(ByteBuffer _bb, GuQinActivityParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GuQinActivityParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RecommendQuestLinkList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendQuestLinkListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRecommendQuestLinkListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public Span<byte> GetRecommendQuestLabelBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRecommendQuestLabelArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public string MaleMontagePaths(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string FemaleMontagePaths(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetUiCameraIdBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetUiCameraIdArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string[] FemaleMontagePaths()
	{
		return FemaleMontagePathsIter().ToArray();
	}

	public IEnumerable<string> FemaleMontagePathsIter()
	{
		int length = FemaleMontagePathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = FemaleMontagePaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MaleMontagePaths()
	{
		return MaleMontagePathsIter().ToArray();
	}

	public IEnumerable<string> MaleMontagePathsIter()
	{
		int length = MaleMontagePathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = MaleMontagePaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] RecommendQuestLinkList()
	{
		return GetRecommendQuestLinkListArray();
	}

	public IEnumerable<int> RecommendQuestLinkListIter()
	{
		int length = RecommendQuestLinkListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendQuestLinkList(i);
		}
	}
}
