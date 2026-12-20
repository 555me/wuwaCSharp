using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DamageText : IFlatbufferObject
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

	public string CommonIcon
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

	public string CritIcon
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

	public string CritNiagaraPath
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

	public string TextColor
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

	public string StrokeColor
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CritTextColor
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

	public string CritStrokeColor
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int MinDeviationX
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

	public int MinDeviationY
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxDeviationX
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxDeviationY
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string OwnDamageSequence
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

	public string OwnCriticalDamageSequence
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

	public string MonsterDamageSequence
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

	public string MonsterCriticalDamageSequence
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

	public string DamageTextSequence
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

	public bool IsPreload
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int OwnCommonDamageCurvePathLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OwnCriticalDamageCurvePathLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MonsterCommonDamageCurvePathLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MonsterCriticalDamageCurvePathLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool UseForOptimization
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float IconScale
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TextUiType
	{
		get
		{
			int num = __p.__offset(54);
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

	public static DamageText GetRootAsDamageText(ByteBuffer _bb)
	{
		return GetRootAsDamageText(_bb, default);
	}

	public static DamageText GetRootAsDamageText(ByteBuffer _bb, DamageText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DamageText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCommonIconBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCommonIconArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCritIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCritIconArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCritNiagaraPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCritNiagaraPathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTextColorBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTextColorArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStrokeColorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetStrokeColorArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCritTextColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCritTextColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCritStrokeColorBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetCritStrokeColorArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOwnDamageSequenceBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetOwnDamageSequenceArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOwnCriticalDamageSequenceBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetOwnCriticalDamageSequenceArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterDamageSequenceBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetMonsterDamageSequenceArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMonsterCriticalDamageSequenceBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetMonsterCriticalDamageSequenceArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDamageTextSequenceBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetDamageTextSequenceArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public string OwnCommonDamageCurvePath(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string OwnCriticalDamageCurvePath(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MonsterCommonDamageCurvePath(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string MonsterCriticalDamageCurvePath(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public string[] MonsterCommonDamageCurvePath()
	{
		return MonsterCommonDamageCurvePathIter().ToArray();
	}

	public IEnumerable<string> MonsterCommonDamageCurvePathIter()
	{
		int length = MonsterCommonDamageCurvePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = MonsterCommonDamageCurvePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] MonsterCriticalDamageCurvePath()
	{
		return MonsterCriticalDamageCurvePathIter().ToArray();
	}

	public IEnumerable<string> MonsterCriticalDamageCurvePathIter()
	{
		int length = MonsterCriticalDamageCurvePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = MonsterCriticalDamageCurvePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] OwnCommonDamageCurvePath()
	{
		return OwnCommonDamageCurvePathIter().ToArray();
	}

	public IEnumerable<string> OwnCommonDamageCurvePathIter()
	{
		int length = OwnCommonDamageCurvePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = OwnCommonDamageCurvePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] OwnCriticalDamageCurvePath()
	{
		return OwnCriticalDamageCurvePathIter().ToArray();
	}

	public IEnumerable<string> OwnCriticalDamageCurvePathIter()
	{
		int length = OwnCriticalDamageCurvePathLength;
		for (int i = 0; i < length; i++)
		{
			string text = OwnCriticalDamageCurvePath(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
