using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct WanderingTrailsFunFact : IFlatbufferObject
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

	public int ZoneId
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

	public int AreaId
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

	public int MajorType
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

	public int SecondType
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

	public int UnlockConditionGroup
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FinishConditionGroup
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HideConditionGroup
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

	public bool CanAccessFinish
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Name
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CoverImage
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

	public int AccessConditionsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AccessWaysLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string EnterImage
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

	public string EnterBgImage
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

	public string ShowImage
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ExtraParamLength
	{
		get
		{
			int num = __p.__offset(38);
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

	public static WanderingTrailsFunFact GetRootAsWanderingTrailsFunFact(ByteBuffer _bb)
	{
		return GetRootAsWanderingTrailsFunFact(_bb, default);
	}

	public static WanderingTrailsFunFact GetRootAsWanderingTrailsFunFact(ByteBuffer _bb, WanderingTrailsFunFact obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public WanderingTrailsFunFact __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCoverImageBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetCoverImageArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public int AccessConditions(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAccessConditionsBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetAccessConditionsArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public IntArray? AccessWays(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetEnterImageBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetEnterImageArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetEnterBgImageBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetEnterBgImageArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShowImageBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetShowImageArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public string ExtraParam(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int[] AccessConditions()
	{
		return GetAccessConditionsArray();
	}

	public IEnumerable<int> AccessConditionsIter()
	{
		int length = AccessConditionsLength;
		for (int i = 0; i < length; i++)
		{
			yield return AccessConditions(i);
		}
	}

	public IntArray[] AccessWays()
	{
		return AccessWaysIter().ToArray();
	}

	public IEnumerable<IntArray> AccessWaysIter()
	{
		int length = AccessWaysLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = AccessWays(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public string[] ExtraParam()
	{
		return ExtraParamIter().ToArray();
	}

	public IEnumerable<string> ExtraParamIter()
	{
		int length = ExtraParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExtraParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
