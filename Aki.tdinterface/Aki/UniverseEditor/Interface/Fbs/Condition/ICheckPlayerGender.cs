using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerGender : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public static ICheckPlayerGender GetRootAsICheckPlayerGender(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerGender(_bb, default);
	}

	public static ICheckPlayerGender GetRootAsICheckPlayerGender(ByteBuffer _bb, ICheckPlayerGender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerGender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerGender> CreateICheckPlayerGender(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EGender Gender = EGender.M)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGender(builder, Gender);
		AddType(builder, Type);
		return EndICheckPlayerGender(builder);
	}

	public static void StartICheckPlayerGender(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGender(FlatBufferBuilder builder, EGender gender)
	{
		builder.AddByte(1, (byte)gender, (byte)0);
	}

	public static Offset<ICheckPlayerGender> EndICheckPlayerGender(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerGender>(builder.EndTable());
	}

	public ICheckPlayerGenderT UnPack()
	{
		ICheckPlayerGenderT checkPlayerGenderT = new ICheckPlayerGenderT();
		UnPackTo(checkPlayerGenderT);
		return checkPlayerGenderT;
	}

	public void UnPackTo(ICheckPlayerGenderT _o)
	{
		_o.Type = Type;
		_o.Gender = Gender;
	}

	public static Offset<ICheckPlayerGender> Pack(FlatBufferBuilder builder, ICheckPlayerGenderT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerGender(builder, _o.Type, _o.Gender);
	}
}
