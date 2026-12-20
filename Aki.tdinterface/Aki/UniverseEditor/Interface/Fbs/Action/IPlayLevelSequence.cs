using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayLevelSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LevelSequencePath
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

	public bool IsEnableCenterOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool KeepUI
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Mark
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

	public TPlayMode PlayMode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TPlayMode.direct;
			}
			return (TPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ILoopRange? LoopRange
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ILoopRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelSequenceTransition IntroType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TLevelSequenceTransition.NONE;
			}
			return (TLevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLevelSequenceTransition OutroType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TLevelSequenceTransition.NONE;
			}
			return (TLevelSequenceTransition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Rate
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IEaseData? RateEase
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsPlayOnTeleport
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCarryCharacter
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IFloatingSubtitleLanguageDiff? PreprocessOperation
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IFloatingSubtitleLanguageDiff).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPlayLevelSequence GetRootAsIPlayLevelSequence(ByteBuffer _bb)
	{
		return GetRootAsIPlayLevelSequence(_bb, default);
	}

	public static IPlayLevelSequence GetRootAsIPlayLevelSequence(ByteBuffer _bb, IPlayLevelSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayLevelSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Intro<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICameraTransition IntroAsICameraTransition()
	{
		return this.Intro<ICameraTransition>().Value;
	}

	public IMaskTransition IntroAsIMaskTransition()
	{
		return this.Intro<IMaskTransition>().Value;
	}

	public TTable? Outro<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICameraTransition OutroAsICameraTransition()
	{
		return this.Outro<ICameraTransition>().Value;
	}

	public IMaskTransition OutroAsIMaskTransition()
	{
		return this.Outro<IMaskTransition>().Value;
	}
}
