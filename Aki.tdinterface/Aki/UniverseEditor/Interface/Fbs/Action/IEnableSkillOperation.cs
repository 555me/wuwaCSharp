using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSkillOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillOperationType.Enable;
			}
			return (ESkillOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableSkillOperation GetRootAsIEnableSkillOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableSkillOperation(_bb, default);
	}

	public static IEnableSkillOperation GetRootAsIEnableSkillOperation(ByteBuffer _bb, IEnableSkillOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSkillOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableSkillOperation> CreateIEnableSkillOperation(FlatBufferBuilder builder, ESkillOperationType Type = ESkillOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnableSkillOperation(builder);
	}

	public static void StartIEnableSkillOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnableSkillOperation> EndIEnableSkillOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSkillOperation>(builder.EndTable());
	}

	public IEnableSkillOperationT UnPack()
	{
		IEnableSkillOperationT enableSkillOperationT = new IEnableSkillOperationT();
		UnPackTo(enableSkillOperationT);
		return enableSkillOperationT;
	}

	public void UnPackTo(IEnableSkillOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnableSkillOperation> Pack(FlatBufferBuilder builder, IEnableSkillOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableSkillOperation(builder, _o.Type);
	}
}
