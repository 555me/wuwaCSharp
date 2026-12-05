using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDelayRemoveAfterSkillFinish : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDelayRemoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDelayRemoveType.DelayRemoveAfterSkillFinish;
			}
			return (EDelayRemoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDelayRemoveAfterSkillFinish GetRootAsIDelayRemoveAfterSkillFinish(ByteBuffer _bb)
	{
		return GetRootAsIDelayRemoveAfterSkillFinish(_bb, default);
	}

	public static IDelayRemoveAfterSkillFinish GetRootAsIDelayRemoveAfterSkillFinish(ByteBuffer _bb, IDelayRemoveAfterSkillFinish obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDelayRemoveAfterSkillFinish __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDelayRemoveAfterSkillFinish> CreateIDelayRemoveAfterSkillFinish(FlatBufferBuilder builder, EDelayRemoveType Type = EDelayRemoveType.DelayRemoveAfterSkillFinish)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDelayRemoveAfterSkillFinish(builder);
	}

	public static void StartIDelayRemoveAfterSkillFinish(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDelayRemoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDelayRemoveAfterSkillFinish> EndIDelayRemoveAfterSkillFinish(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDelayRemoveAfterSkillFinish>(builder.EndTable());
	}

	public IDelayRemoveAfterSkillFinishT UnPack()
	{
		IDelayRemoveAfterSkillFinishT delayRemoveAfterSkillFinishT = new IDelayRemoveAfterSkillFinishT();
		UnPackTo(delayRemoveAfterSkillFinishT);
		return delayRemoveAfterSkillFinishT;
	}

	public void UnPackTo(IDelayRemoveAfterSkillFinishT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDelayRemoveAfterSkillFinish> Pack(FlatBufferBuilder builder, IDelayRemoveAfterSkillFinishT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDelayRemoveAfterSkillFinish(builder, _o.Type);
	}
}
