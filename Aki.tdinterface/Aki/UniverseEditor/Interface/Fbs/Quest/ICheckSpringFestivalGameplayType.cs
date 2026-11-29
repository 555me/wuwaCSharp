using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckSpringFestivalGameplayType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpringFestivalGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpringFestivalGameplayType.MixDrinks;
			}
			return (ESpringFestivalGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSpringFestivalGameplayType GetRootAsICheckSpringFestivalGameplayType(ByteBuffer _bb)
	{
		return GetRootAsICheckSpringFestivalGameplayType(_bb, default);
	}

	public static ICheckSpringFestivalGameplayType GetRootAsICheckSpringFestivalGameplayType(ByteBuffer _bb, ICheckSpringFestivalGameplayType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSpringFestivalGameplayType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckSpringFestivalGameplayType> CreateICheckSpringFestivalGameplayType(FlatBufferBuilder builder, ESpringFestivalGameplayType Type = ESpringFestivalGameplayType.MixDrinks)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckSpringFestivalGameplayType(builder);
	}

	public static void StartICheckSpringFestivalGameplayType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpringFestivalGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckSpringFestivalGameplayType> EndICheckSpringFestivalGameplayType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSpringFestivalGameplayType>(builder.EndTable());
	}

	public ICheckSpringFestivalGameplayTypeT UnPack()
	{
		ICheckSpringFestivalGameplayTypeT checkSpringFestivalGameplayTypeT = new ICheckSpringFestivalGameplayTypeT();
		UnPackTo(checkSpringFestivalGameplayTypeT);
		return checkSpringFestivalGameplayTypeT;
	}

	public void UnPackTo(ICheckSpringFestivalGameplayTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckSpringFestivalGameplayType> Pack(FlatBufferBuilder builder, ICheckSpringFestivalGameplayTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckSpringFestivalGameplayType(builder, _o.Type);
	}
}
