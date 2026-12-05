using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowDestroyCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleControlDestroyCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleControlDestroyCondition.LetGo;
			}
			return (ETeleControlDestroyCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IThrowDestroyCondition GetRootAsIThrowDestroyCondition(ByteBuffer _bb)
	{
		return GetRootAsIThrowDestroyCondition(_bb, default);
	}

	public static IThrowDestroyCondition GetRootAsIThrowDestroyCondition(ByteBuffer _bb, IThrowDestroyCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowDestroyCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IThrowDestroyCondition> CreateIThrowDestroyCondition(FlatBufferBuilder builder, ETeleControlDestroyCondition Type = ETeleControlDestroyCondition.LetGo, float DelayTime = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDelayTime(builder, DelayTime);
		AddType(builder, Type);
		return EndIThrowDestroyCondition(builder);
	}

	public static void StartIThrowDestroyCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleControlDestroyCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static Offset<IThrowDestroyCondition> EndIThrowDestroyCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowDestroyCondition>(builder.EndTable());
	}

	public IThrowDestroyConditionT UnPack()
	{
		IThrowDestroyConditionT throwDestroyConditionT = new IThrowDestroyConditionT();
		UnPackTo(throwDestroyConditionT);
		return throwDestroyConditionT;
	}

	public void UnPackTo(IThrowDestroyConditionT _o)
	{
		_o.Type = Type;
		_o.DelayTime = DelayTime;
	}

	public static Offset<IThrowDestroyCondition> Pack(FlatBufferBuilder builder, IThrowDestroyConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIThrowDestroyCondition(builder, _o.Type, _o.DelayTime);
	}
}
