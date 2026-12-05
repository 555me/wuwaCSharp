using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveDanmakuPool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DanmakuPoolId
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

	public float Weight
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ELiveDanmakuLoopType LoopType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ELiveDanmakuLoopType.OrderOnce;
			}
			return (ELiveDanmakuLoopType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveDanmakuPool GetRootAsILiveDanmakuPool(ByteBuffer _bb)
	{
		return GetRootAsILiveDanmakuPool(_bb, default);
	}

	public static ILiveDanmakuPool GetRootAsILiveDanmakuPool(ByteBuffer _bb, ILiveDanmakuPool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveDanmakuPool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveDanmakuPool> CreateILiveDanmakuPool(FlatBufferBuilder builder, int DanmakuPoolId = 0, float Weight = 0f, float DelayTime = 0f, ELiveDanmakuLoopType LoopType = ELiveDanmakuLoopType.OrderOnce)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDelayTime(builder, DelayTime);
		AddWeight(builder, Weight);
		AddDanmakuPoolId(builder, DanmakuPoolId);
		AddLoopType(builder, LoopType);
		return EndILiveDanmakuPool(builder);
	}

	public static void StartILiveDanmakuPool(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDanmakuPoolId(FlatBufferBuilder builder, int danmakuPoolId)
	{
		builder.AddInt(0, danmakuPoolId, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, float weight)
	{
		builder.AddFloat(1, weight, 0.0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(2, delayTime, 0.0);
	}

	public static void AddLoopType(FlatBufferBuilder builder, ELiveDanmakuLoopType loopType)
	{
		builder.AddByte(3, (byte)loopType, (byte)0);
	}

	public static Offset<ILiveDanmakuPool> EndILiveDanmakuPool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveDanmakuPool>(builder.EndTable());
	}

	public ILiveDanmakuPoolT UnPack()
	{
		ILiveDanmakuPoolT liveDanmakuPoolT = new ILiveDanmakuPoolT();
		UnPackTo(liveDanmakuPoolT);
		return liveDanmakuPoolT;
	}

	public void UnPackTo(ILiveDanmakuPoolT _o)
	{
		_o.DanmakuPoolId = DanmakuPoolId;
		_o.Weight = Weight;
		_o.DelayTime = DelayTime;
		_o.LoopType = LoopType;
	}

	public static Offset<ILiveDanmakuPool> Pack(FlatBufferBuilder builder, ILiveDanmakuPoolT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveDanmakuPool(builder, _o.DanmakuPoolId, _o.Weight, _o.DelayTime, _o.LoopType);
	}
}
