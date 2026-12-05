using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecClientBattleActionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExecClientBattleActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExecClientBattleActionType.SendTagEventToControlCharacter;
			}
			return (EExecClientBattleActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExecClientBattleActionType GetRootAsIExecClientBattleActionType(ByteBuffer _bb)
	{
		return GetRootAsIExecClientBattleActionType(_bb, default);
	}

	public static IExecClientBattleActionType GetRootAsIExecClientBattleActionType(ByteBuffer _bb, IExecClientBattleActionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecClientBattleActionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExecClientBattleActionType> CreateIExecClientBattleActionType(FlatBufferBuilder builder, EExecClientBattleActionType Type = EExecClientBattleActionType.SendTagEventToControlCharacter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExecClientBattleActionType(builder);
	}

	public static void StartIExecClientBattleActionType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExecClientBattleActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExecClientBattleActionType> EndIExecClientBattleActionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecClientBattleActionType>(builder.EndTable());
	}

	public IExecClientBattleActionTypeT UnPack()
	{
		IExecClientBattleActionTypeT execClientBattleActionTypeT = new IExecClientBattleActionTypeT();
		UnPackTo(execClientBattleActionTypeT);
		return execClientBattleActionTypeT;
	}

	public void UnPackTo(IExecClientBattleActionTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExecClientBattleActionType> Pack(FlatBufferBuilder builder, IExecClientBattleActionTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExecClientBattleActionType(builder, _o.Type);
	}
}
