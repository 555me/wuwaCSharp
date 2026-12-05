using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKurotatoConditionStepShopping : IFlatbufferObject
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

	public static IKurotatoConditionStepShopping GetRootAsIKurotatoConditionStepShopping(ByteBuffer _bb)
	{
		return GetRootAsIKurotatoConditionStepShopping(_bb, default);
	}

	public static IKurotatoConditionStepShopping GetRootAsIKurotatoConditionStepShopping(ByteBuffer _bb, IKurotatoConditionStepShopping obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKurotatoConditionStepShopping __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IKurotatoConditionStepShopping> CreateIKurotatoConditionStepShopping(FlatBufferBuilder builder, EKurotatoConditionStep Type = EKurotatoConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIKurotatoConditionStepShopping(builder);
	}

	public static void StartIKurotatoConditionStepShopping(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EKurotatoConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IKurotatoConditionStepShopping> EndIKurotatoConditionStepShopping(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKurotatoConditionStepShopping>(builder.EndTable());
	}

	public IKurotatoConditionStepShoppingT UnPack()
	{
		IKurotatoConditionStepShoppingT kurotatoConditionStepShoppingT = new IKurotatoConditionStepShoppingT();
		UnPackTo(kurotatoConditionStepShoppingT);
		return kurotatoConditionStepShoppingT;
	}

	public void UnPackTo(IKurotatoConditionStepShoppingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IKurotatoConditionStepShopping> Pack(FlatBufferBuilder builder, IKurotatoConditionStepShoppingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIKurotatoConditionStepShopping(builder, _o.Type);
	}
}
