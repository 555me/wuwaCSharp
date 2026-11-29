using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILogicProgramSpecialProcessOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELogicProgramSpecialProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELogicProgramSpecialProcess.DisableURO;
			}
			return (ELogicProgramSpecialProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILogicProgramSpecialProcessOperation GetRootAsILogicProgramSpecialProcessOperation(ByteBuffer _bb)
	{
		return GetRootAsILogicProgramSpecialProcessOperation(_bb, default);
	}

	public static ILogicProgramSpecialProcessOperation GetRootAsILogicProgramSpecialProcessOperation(ByteBuffer _bb, ILogicProgramSpecialProcessOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILogicProgramSpecialProcessOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILogicProgramSpecialProcessOperation> CreateILogicProgramSpecialProcessOperation(FlatBufferBuilder builder, ELogicProgramSpecialProcess Type = ELogicProgramSpecialProcess.DisableURO)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILogicProgramSpecialProcessOperation(builder);
	}

	public static void StartILogicProgramSpecialProcessOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELogicProgramSpecialProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILogicProgramSpecialProcessOperation> EndILogicProgramSpecialProcessOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILogicProgramSpecialProcessOperation>(builder.EndTable());
	}

	public ILogicProgramSpecialProcessOperationT UnPack()
	{
		ILogicProgramSpecialProcessOperationT logicProgramSpecialProcessOperationT = new ILogicProgramSpecialProcessOperationT();
		UnPackTo(logicProgramSpecialProcessOperationT);
		return logicProgramSpecialProcessOperationT;
	}

	public void UnPackTo(ILogicProgramSpecialProcessOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILogicProgramSpecialProcessOperation> Pack(FlatBufferBuilder builder, ILogicProgramSpecialProcessOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILogicProgramSpecialProcessOperation(builder, _o.Type);
	}
}
