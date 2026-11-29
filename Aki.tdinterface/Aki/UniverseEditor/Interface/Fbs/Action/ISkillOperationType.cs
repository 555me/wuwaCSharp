using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISkillOperationType : IFlatbufferObject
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

	public static ISkillOperationType GetRootAsISkillOperationType(ByteBuffer _bb)
	{
		return GetRootAsISkillOperationType(_bb, default);
	}

	public static ISkillOperationType GetRootAsISkillOperationType(ByteBuffer _bb, ISkillOperationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkillOperationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISkillOperationType> CreateISkillOperationType(FlatBufferBuilder builder, ESkillOperationType Type = ESkillOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISkillOperationType(builder);
	}

	public static void StartISkillOperationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISkillOperationType> EndISkillOperationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkillOperationType>(builder.EndTable());
	}

	public ISkillOperationTypeT UnPack()
	{
		ISkillOperationTypeT skillOperationTypeT = new ISkillOperationTypeT();
		UnPackTo(skillOperationTypeT);
		return skillOperationTypeT;
	}

	public void UnPackTo(ISkillOperationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISkillOperationType> Pack(FlatBufferBuilder builder, ISkillOperationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISkillOperationType(builder, _o.Type);
	}
}
