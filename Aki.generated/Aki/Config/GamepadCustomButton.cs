using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GamepadCustomButton : IFlatbufferObject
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

	public string Name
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

	public int ButtonType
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

	public string ActionName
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

	public int DisableTagsLength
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

	public int EnableTagIdsLength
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

	public int VisibleTagsLength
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

	public int HiddenTagsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GamepadCustomButton GetRootAsGamepadCustomButton(ByteBuffer _bb)
	{
		return GetRootAsGamepadCustomButton(_bb, default);
	}

	public static GamepadCustomButton GetRootAsGamepadCustomButton(ByteBuffer _bb, GamepadCustomButton obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GamepadCustomButton __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetActionNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetActionNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public int DisableTags(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDisableTagsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetDisableTagsArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int EnableTagIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnableTagIdsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetEnableTagIdsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int VisibleTags(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVisibleTagsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetVisibleTagsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public int HiddenTags(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHiddenTagsBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetHiddenTagsArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public int[] DisableTags()
	{
		return GetDisableTagsArray();
	}

	public IEnumerable<int> DisableTagsIter()
	{
		int length = DisableTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return DisableTags(i);
		}
	}

	public int[] EnableTagIds()
	{
		return GetEnableTagIdsArray();
	}

	public IEnumerable<int> EnableTagIdsIter()
	{
		int length = EnableTagIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnableTagIds(i);
		}
	}

	public int[] HiddenTags()
	{
		return GetHiddenTagsArray();
	}

	public IEnumerable<int> HiddenTagsIter()
	{
		int length = HiddenTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return HiddenTags(i);
		}
	}

	public int[] VisibleTags()
	{
		return GetVisibleTagsArray();
	}

	public IEnumerable<int> VisibleTagsIter()
	{
		int length = VisibleTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return VisibleTags(i);
		}
	}
}
