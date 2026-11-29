using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreGenderCondtion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGender Gender
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGender.M;
			}
			return (EGender)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPreGenderCondtion GetRootAsIPreGenderCondtion(ByteBuffer _bb)
	{
		return GetRootAsIPreGenderCondtion(_bb, default);
	}

	public static IPreGenderCondtion GetRootAsIPreGenderCondtion(ByteBuffer _bb, IPreGenderCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreGenderCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreGenderCondtion> CreateIPreGenderCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, EGender Gender = EGender.M)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGender(builder, Gender);
		AddType(builder, Type);
		return EndIPreGenderCondtion(builder);
	}

	public static void StartIPreGenderCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGender(FlatBufferBuilder builder, EGender gender)
	{
		builder.AddByte(1, (byte)gender, (byte)0);
	}

	public static Offset<IPreGenderCondtion> EndIPreGenderCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreGenderCondtion>(builder.EndTable());
	}

	public IPreGenderCondtionT UnPack()
	{
		IPreGenderCondtionT preGenderCondtionT = new IPreGenderCondtionT();
		UnPackTo(preGenderCondtionT);
		return preGenderCondtionT;
	}

	public void UnPackTo(IPreGenderCondtionT _o)
	{
		_o.Type = Type;
		_o.Gender = Gender;
	}

	public static Offset<IPreGenderCondtion> Pack(FlatBufferBuilder builder, IPreGenderCondtionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPreGenderCondtion(builder, _o.Type, _o.Gender);
	}
}
