using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2Condition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidConditionDescription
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

	public string TargetPreviewImagePath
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

	public ITakePhoto2TimeCondition? TimeCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2TimeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2PosCondition? PosCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2PosCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2CameraFovCondition? FovCondition
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2CameraFovCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhoto2SequenceCondition? SequenceCondition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2SequenceCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string BoundCameraSeqPath
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BackgroundImagePath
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

	public int PhotoTargetsTypeLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PhotoTargetsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITakePhoto2BeforeYourEyesMode? PhotoMode
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2BeforeYourEyesMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanDetectWhenNotTracking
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

	public ITakePhoto2CustomFovRange? CustomFovRange
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2CustomFovRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITakePhoto2Condition GetRootAsITakePhoto2Condition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2Condition(_bb, default);
	}

	public static ITakePhoto2Condition GetRootAsITakePhoto2Condition(ByteBuffer _bb, ITakePhoto2Condition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2Condition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTakePhoto2TargetConfig PhotoTargetsType(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return TTakePhoto2TargetConfig.NONE;
		}
		return (TTakePhoto2TargetConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? PhotoTargets<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
