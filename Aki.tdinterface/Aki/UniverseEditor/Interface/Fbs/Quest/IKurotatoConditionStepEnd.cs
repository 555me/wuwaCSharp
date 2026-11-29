using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKurotatoConditionStepEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EKurotatoConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EKurotatoConditionStep.Prepare;
			}
			return (EKurotatoConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IKurotatoConditionStepEnd GetRootAsIKurotatoConditionStepEnd(ByteBuffer _bb)
	{
		return GetRootAsIKurotatoConditionStepEnd(_bb, default);
	}

	public static IKurotatoConditionStepEnd GetRootAsIKurotatoConditionStepEnd(ByteBuffer _bb, IKurotatoConditionStepEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKurotatoConditionStepEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IKurotatoConditionStepEnd> CreateIKurotatoConditionStepEnd(FlatBufferBuilder builder, EKurotatoConditionStep Type = EKurotatoConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIKurotatoConditionStepEnd(builder);
	}

	public static void StartIKurotatoConditionStepEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EKurotatoConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IKurotatoConditionStepEnd> EndIKurotatoConditionStepEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKurotatoConditionStepEnd>(builder.EndTable());
	}

	public IKurotatoConditionStepEndT UnPack()
	{
		IKurotatoConditionStepEndT kurotatoConditionStepEndT = new IKurotatoConditionStepEndT();
		UnPackTo(kurotatoConditionStepEndT);
		return kurotatoConditionStepEndT;
	}

	public void UnPackTo(IKurotatoConditionStepEndT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IKurotatoConditionStepEnd> Pack(FlatBufferBuilder builder, IKurotatoConditionStepEndT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIKurotatoConditionStepEnd(builder, _o.Type);
	}
}
