using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleBuff : IFlatbufferObject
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

	public int TargetSelectType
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

	public int TargetSelectParamsLength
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

	public int BuffShowType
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

	public int EffectType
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

	public int EffectParamsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleBuff GetRootAsPhantomBattleBuff(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleBuff(_bb, default);
	}

	public static PhantomBattleBuff GetRootAsPhantomBattleBuff(ByteBuffer _bb, PhantomBattleBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string TargetSelectParams(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string EffectParams(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] EffectParams()
	{
		return EffectParamsIter().ToArray();
	}

	public IEnumerable<string> EffectParamsIter()
	{
		int length = EffectParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = EffectParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] TargetSelectParams()
	{
		return TargetSelectParamsIter().ToArray();
	}

	public IEnumerable<string> TargetSelectParamsIter()
	{
		int length = TargetSelectParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = TargetSelectParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
