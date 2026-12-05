using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRollBlockLaunchMethodInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockLaunchMethod Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockLaunchMethod.Interact;
			}
			return (ERollBlockLaunchMethod)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockLaunchMethodInteract GetRootAsIRollBlockLaunchMethodInteract(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockLaunchMethodInteract(_bb, default);
	}

	public static IRollBlockLaunchMethodInteract GetRootAsIRollBlockLaunchMethodInteract(ByteBuffer _bb, IRollBlockLaunchMethodInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockLaunchMethodInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockLaunchMethodInteract> CreateIRollBlockLaunchMethodInteract(FlatBufferBuilder builder, ERollBlockLaunchMethod Type = ERollBlockLaunchMethod.Interact, int TargetId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetId(builder, TargetId);
		AddType(builder, Type);
		return EndIRollBlockLaunchMethodInteract(builder);
	}

	public static void StartIRollBlockLaunchMethodInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockLaunchMethod type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetId(FlatBufferBuilder builder, int targetId)
	{
		builder.AddInt(1, targetId, 0);
	}

	public static Offset<IRollBlockLaunchMethodInteract> EndIRollBlockLaunchMethodInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockLaunchMethodInteract>(builder.EndTable());
	}

	public IRollBlockLaunchMethodInteractT UnPack()
	{
		IRollBlockLaunchMethodInteractT rollBlockLaunchMethodInteractT = new IRollBlockLaunchMethodInteractT();
		UnPackTo(rollBlockLaunchMethodInteractT);
		return rollBlockLaunchMethodInteractT;
	}

	public void UnPackTo(IRollBlockLaunchMethodInteractT _o)
	{
		_o.Type = Type;
		_o.TargetId = TargetId;
	}

	public static Offset<IRollBlockLaunchMethodInteract> Pack(FlatBufferBuilder builder, IRollBlockLaunchMethodInteractT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockLaunchMethodInteract(builder, _o.Type, _o.TargetId);
	}
}
