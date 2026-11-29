using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDelayRemoveType : IFlatbufferObject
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

	public static IDelayRemoveType GetRootAsIDelayRemoveType(ByteBuffer _bb)
	{
		return GetRootAsIDelayRemoveType(_bb, default);
	}

	public static IDelayRemoveType GetRootAsIDelayRemoveType(ByteBuffer _bb, IDelayRemoveType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDelayRemoveType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDelayRemoveType> CreateIDelayRemoveType(FlatBufferBuilder builder, EDelayRemoveType Type = EDelayRemoveType.DelayRemoveAfterSkillFinish)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDelayRemoveType(builder);
	}

	public static void StartIDelayRemoveType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDelayRemoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDelayRemoveType> EndIDelayRemoveType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDelayRemoveType>(builder.EndTable());
	}

	public IDelayRemoveTypeT UnPack()
	{
		IDelayRemoveTypeT delayRemoveTypeT = new IDelayRemoveTypeT();
		UnPackTo(delayRemoveTypeT);
		return delayRemoveTypeT;
	}

	public void UnPackTo(IDelayRemoveTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDelayRemoveType> Pack(FlatBufferBuilder builder, IDelayRemoveTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDelayRemoveType(builder, _o.Type);
	}
}
