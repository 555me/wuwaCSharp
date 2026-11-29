using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IStopCombatOperationReplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStopCombatOperationReplay GetRootAsIStopCombatOperationReplay(ByteBuffer _bb)
	{
		return GetRootAsIStopCombatOperationReplay(_bb, default);
	}

	public static IStopCombatOperationReplay GetRootAsIStopCombatOperationReplay(ByteBuffer _bb, IStopCombatOperationReplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopCombatOperationReplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopCombatOperationReplay> CreateIStopCombatOperationReplay(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStopCombatOperationReplay(builder);
	}

	public static void StartIStopCombatOperationReplay(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStopCombatOperationReplay> EndIStopCombatOperationReplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopCombatOperationReplay>(builder.EndTable());
	}

	public IStopCombatOperationReplayT UnPack()
	{
		IStopCombatOperationReplayT stopCombatOperationReplayT = new IStopCombatOperationReplayT();
		UnPackTo(stopCombatOperationReplayT);
		return stopCombatOperationReplayT;
	}

	public void UnPackTo(IStopCombatOperationReplayT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStopCombatOperationReplay> Pack(FlatBufferBuilder builder, IStopCombatOperationReplayT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStopCombatOperationReplay(builder, _o.Type);
	}
}
