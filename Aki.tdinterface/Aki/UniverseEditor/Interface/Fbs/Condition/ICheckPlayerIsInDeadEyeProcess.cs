using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerIsInDeadEyeProcess : IFlatbufferObject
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

	public bool IsInDeadEyeProcess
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

	public static ICheckPlayerIsInDeadEyeProcess GetRootAsICheckPlayerIsInDeadEyeProcess(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerIsInDeadEyeProcess(_bb, default);
	}

	public static ICheckPlayerIsInDeadEyeProcess GetRootAsICheckPlayerIsInDeadEyeProcess(ByteBuffer _bb, ICheckPlayerIsInDeadEyeProcess obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerIsInDeadEyeProcess __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerIsInDeadEyeProcess> CreateICheckPlayerIsInDeadEyeProcess(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsInDeadEyeProcess = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsInDeadEyeProcess(builder, IsInDeadEyeProcess);
		AddType(builder, Type);
		return EndICheckPlayerIsInDeadEyeProcess(builder);
	}

	public static void StartICheckPlayerIsInDeadEyeProcess(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsInDeadEyeProcess(FlatBufferBuilder builder, bool isInDeadEyeProcess)
	{
		builder.AddBool(1, isInDeadEyeProcess, false);
	}

	public static Offset<ICheckPlayerIsInDeadEyeProcess> EndICheckPlayerIsInDeadEyeProcess(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerIsInDeadEyeProcess>(builder.EndTable());
	}

	public ICheckPlayerIsInDeadEyeProcessT UnPack()
	{
		ICheckPlayerIsInDeadEyeProcessT checkPlayerIsInDeadEyeProcessT = new ICheckPlayerIsInDeadEyeProcessT();
		UnPackTo(checkPlayerIsInDeadEyeProcessT);
		return checkPlayerIsInDeadEyeProcessT;
	}

	public void UnPackTo(ICheckPlayerIsInDeadEyeProcessT _o)
	{
		_o.Type = Type;
		_o.IsInDeadEyeProcess = IsInDeadEyeProcess;
	}

	public static Offset<ICheckPlayerIsInDeadEyeProcess> Pack(FlatBufferBuilder builder, ICheckPlayerIsInDeadEyeProcessT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerIsInDeadEyeProcess(builder, _o.Type, _o.IsInDeadEyeProcess);
	}
}
