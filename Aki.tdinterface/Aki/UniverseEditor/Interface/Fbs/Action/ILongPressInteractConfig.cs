using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float PressDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ILongPressEffectConfig? PressEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLongPressInteractStyleConfig StyleType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TLongPressInteractStyleConfig.NONE;
			}
			return (TLongPressInteractStyleConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ResetFromCurrentProgress
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILongPressButtonActionMapping? LongPressButtonActionMapping
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ILongPressButtonActionMapping).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LongPressStartActionsLength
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

	public int LongPressInterruptedActionsLength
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

	public int LongPressSuccessActionsLength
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

	public int LongPressProgressActionsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILongPressInteractConfig GetRootAsILongPressInteractConfig(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractConfig(_bb, default);
	}

	public static ILongPressInteractConfig GetRootAsILongPressInteractConfig(ByteBuffer _bb, ILongPressInteractConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILongPressInteractStyleConfigDefault StyleAsILongPressInteractStyleConfigDefault()
	{
		return this.Style<ILongPressInteractStyleConfigDefault>().Value;
	}

	public ILongPressInteractStyleConfigTimeBackInteract StyleAsILongPressInteractStyleConfigTimeBackInteract()
	{
		return this.Style<ILongPressInteractStyleConfigTimeBackInteract>().Value;
	}

	public ILongPressInteractStyleCoreFix StyleAsILongPressInteractStyleCoreFix()
	{
		return this.Style<ILongPressInteractStyleCoreFix>().Value;
	}

	public ILongPressInteractStyleSwordRider StyleAsILongPressInteractStyleSwordRider()
	{
		return this.Style<ILongPressInteractStyleSwordRider>().Value;
	}

	public IActionInfo? LongPressStartActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LongPressInterruptedActions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LongPressSuccessActions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ILongPressProgressAction? LongPressProgressActions(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(ILongPressProgressAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
