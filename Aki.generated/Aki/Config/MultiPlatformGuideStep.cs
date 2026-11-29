using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MultiPlatformGuideStep : IFlatbufferObject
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

	public int KeyboardStepIdLength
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

	public int GamepadStepIdLength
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

	public int MobileStepIdLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MultiPlatformGuideStep GetRootAsMultiPlatformGuideStep(ByteBuffer _bb)
	{
		return GetRootAsMultiPlatformGuideStep(_bb, default);
	}

	public static MultiPlatformGuideStep GetRootAsMultiPlatformGuideStep(ByteBuffer _bb, MultiPlatformGuideStep obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MultiPlatformGuideStep __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int KeyboardStepId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetKeyboardStepIdBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetKeyboardStepIdArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int GamepadStepId(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGamepadStepIdBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGamepadStepIdArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int MobileStepId(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMobileStepIdBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMobileStepIdArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] GamepadStepId()
	{
		return GetGamepadStepIdArray();
	}

	public IEnumerable<int> GamepadStepIdIter()
	{
		int length = GamepadStepIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return GamepadStepId(i);
		}
	}

	public int[] KeyboardStepId()
	{
		return GetKeyboardStepIdArray();
	}

	public IEnumerable<int> KeyboardStepIdIter()
	{
		int length = KeyboardStepIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return KeyboardStepId(i);
		}
	}

	public int[] MobileStepId()
	{
		return GetMobileStepIdArray();
	}

	public IEnumerable<int> MobileStepIdIter()
	{
		int length = MobileStepIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return MobileStepId(i);
		}
	}
}
