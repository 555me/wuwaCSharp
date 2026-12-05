using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerIsInMotorcycleCruise : IFlatbufferObject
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

	public bool IsInMotorcycleCruise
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerIsInMotorcycleCruise GetRootAsICheckPlayerIsInMotorcycleCruise(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerIsInMotorcycleCruise(_bb, default);
	}

	public static ICheckPlayerIsInMotorcycleCruise GetRootAsICheckPlayerIsInMotorcycleCruise(ByteBuffer _bb, ICheckPlayerIsInMotorcycleCruise obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerIsInMotorcycleCruise __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerIsInMotorcycleCruise> CreateICheckPlayerIsInMotorcycleCruise(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsInMotorcycleCruise = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsInMotorcycleCruise(builder, IsInMotorcycleCruise);
		AddType(builder, Type);
		return EndICheckPlayerIsInMotorcycleCruise(builder);
	}

	public static void StartICheckPlayerIsInMotorcycleCruise(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsInMotorcycleCruise(FlatBufferBuilder builder, bool isInMotorcycleCruise)
	{
		builder.AddBool(1, isInMotorcycleCruise, false);
	}

	public static Offset<ICheckPlayerIsInMotorcycleCruise> EndICheckPlayerIsInMotorcycleCruise(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerIsInMotorcycleCruise>(builder.EndTable());
	}

	public ICheckPlayerIsInMotorcycleCruiseT UnPack()
	{
		ICheckPlayerIsInMotorcycleCruiseT checkPlayerIsInMotorcycleCruiseT = new ICheckPlayerIsInMotorcycleCruiseT();
		UnPackTo(checkPlayerIsInMotorcycleCruiseT);
		return checkPlayerIsInMotorcycleCruiseT;
	}

	public void UnPackTo(ICheckPlayerIsInMotorcycleCruiseT _o)
	{
		_o.Type = Type;
		_o.IsInMotorcycleCruise = IsInMotorcycleCruise;
	}

	public static Offset<ICheckPlayerIsInMotorcycleCruise> Pack(FlatBufferBuilder builder, ICheckPlayerIsInMotorcycleCruiseT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerIsInMotorcycleCruise(builder, _o.Type, _o.IsInMotorcycleCruise);
	}
}
