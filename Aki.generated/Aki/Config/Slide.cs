using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Slide : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, float>? FallingLateralFrictionsCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FallingLateralFrictionsLength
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

	public float SlideFriction
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 2f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SlideAccel
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SlideAccelUp
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SlideAccelDown
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxSlideHorizontalSeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 500f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? SlideModeSwitchRange
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool Ski
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float SkiMaxSpHor
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 2000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SkiMaxSpVer
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 2000f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float JumpRate
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TurnSpeed
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 720f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? SkiHorizontalInputSpeedThreshold
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SpeedReduceCurve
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Slide GetRootAsSlide(ByteBuffer _bb)
	{
		return GetRootAsSlide(_bb, default);
	}

	public static Slide GetRootAsSlide(ByteBuffer _bb, Slide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Slide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public DicIntFloat? FallingLateralFrictions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntFloat).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSpeedReduceCurveBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSpeedReduceCurveArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Dictionary<int, float> FallingLateralFrictions()
	{
		return FallingLateralFrictionsIter().ToDictionary((DicIntFloat element) => element.Key, (DicIntFloat element) => element.Value);
	}

	public IEnumerable<DicIntFloat> FallingLateralFrictionsIter()
	{
		int length = FallingLateralFrictionsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntFloat? dicIntFloat = FallingLateralFrictions(i);
			if (dicIntFloat.HasValue)
			{
				yield return dicIntFloat.Value;
			}
		}
	}

	public float? GetFallingLateralFrictions(int key)
	{
		EnsureFallingLateralFrictionsCacheIfNeeded();
		if (!FallingLateralFrictionsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureFallingLateralFrictionsCacheIfNeeded()
	{
		if (FallingLateralFrictionsCache == null)
		{
			FallingLateralFrictionsCache = FallingLateralFrictionsIter().ToFrozenDictionary((DicIntFloat kvp) => kvp.Key, (DicIntFloat kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, float> GetFallingLateralFrictionsFrozenDict()
	{
		EnsureFallingLateralFrictionsCacheIfNeeded();
		return FallingLateralFrictionsCache;
	}
}
