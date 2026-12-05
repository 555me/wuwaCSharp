using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct BlackSwordUIAsset : IFlatbufferObject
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

	public int LevelColorsLength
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

	public int PatternPathsLength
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

	public int StarPathsLength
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

	public int CountDownTextAssetLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BlackSwordUIAsset GetRootAsBlackSwordUIAsset(ByteBuffer _bb)
	{
		return GetRootAsBlackSwordUIAsset(_bb, default);
	}

	public static BlackSwordUIAsset GetRootAsBlackSwordUIAsset(ByteBuffer _bb, BlackSwordUIAsset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BlackSwordUIAsset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string LevelColors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string PatternPaths(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string StarPaths(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string CountDownTextAsset(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] CountDownTextAsset()
	{
		return CountDownTextAssetIter().ToArray();
	}

	public IEnumerable<string> CountDownTextAssetIter()
	{
		int length = CountDownTextAssetLength;
		for (int i = 0; i < length; i++)
		{
			string text = CountDownTextAsset(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] LevelColors()
	{
		return LevelColorsIter().ToArray();
	}

	public IEnumerable<string> LevelColorsIter()
	{
		int length = LevelColorsLength;
		for (int i = 0; i < length; i++)
		{
			string text = LevelColors(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] PatternPaths()
	{
		return PatternPathsIter().ToArray();
	}

	public IEnumerable<string> PatternPathsIter()
	{
		int length = PatternPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = PatternPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] StarPaths()
	{
		return StarPathsIter().ToArray();
	}

	public IEnumerable<string> StarPathsIter()
	{
		int length = StarPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = StarPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
