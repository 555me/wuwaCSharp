using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStorySuccessfulEvacuation : IFlatbufferObject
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

	public bool IsSuccessful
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

	public static ICheckHonamiStorySuccessfulEvacuation GetRootAsICheckHonamiStorySuccessfulEvacuation(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStorySuccessfulEvacuation(_bb, default);
	}

	public static ICheckHonamiStorySuccessfulEvacuation GetRootAsICheckHonamiStorySuccessfulEvacuation(ByteBuffer _bb, ICheckHonamiStorySuccessfulEvacuation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStorySuccessfulEvacuation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStorySuccessfulEvacuation> CreateICheckHonamiStorySuccessfulEvacuation(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsSuccessful = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsSuccessful(builder, IsSuccessful);
		AddType(builder, Type);
		return EndICheckHonamiStorySuccessfulEvacuation(builder);
	}

	public static void StartICheckHonamiStorySuccessfulEvacuation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsSuccessful(FlatBufferBuilder builder, bool isSuccessful)
	{
		builder.AddBool(1, isSuccessful, false);
	}

	public static Offset<ICheckHonamiStorySuccessfulEvacuation> EndICheckHonamiStorySuccessfulEvacuation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStorySuccessfulEvacuation>(builder.EndTable());
	}

	public ICheckHonamiStorySuccessfulEvacuationT UnPack()
	{
		ICheckHonamiStorySuccessfulEvacuationT checkHonamiStorySuccessfulEvacuationT = new ICheckHonamiStorySuccessfulEvacuationT();
		UnPackTo(checkHonamiStorySuccessfulEvacuationT);
		return checkHonamiStorySuccessfulEvacuationT;
	}

	public void UnPackTo(ICheckHonamiStorySuccessfulEvacuationT _o)
	{
		_o.Type = Type;
		_o.IsSuccessful = IsSuccessful;
	}

	public static Offset<ICheckHonamiStorySuccessfulEvacuation> Pack(FlatBufferBuilder builder, ICheckHonamiStorySuccessfulEvacuationT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStorySuccessfulEvacuation(builder, _o.Type, _o.IsSuccessful);
	}
}
