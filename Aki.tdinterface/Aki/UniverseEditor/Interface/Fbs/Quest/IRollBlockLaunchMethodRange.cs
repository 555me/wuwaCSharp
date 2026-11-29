using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRollBlockLaunchMethodRange : IFlatbufferObject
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

	public static IRollBlockLaunchMethodRange GetRootAsIRollBlockLaunchMethodRange(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockLaunchMethodRange(_bb, default);
	}

	public static IRollBlockLaunchMethodRange GetRootAsIRollBlockLaunchMethodRange(ByteBuffer _bb, IRollBlockLaunchMethodRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockLaunchMethodRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockLaunchMethodRange> CreateIRollBlockLaunchMethodRange(FlatBufferBuilder builder, ERollBlockLaunchMethod Type = ERollBlockLaunchMethod.Interact, int TargetId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetId(builder, TargetId);
		AddType(builder, Type);
		return EndIRollBlockLaunchMethodRange(builder);
	}

	public static void StartIRollBlockLaunchMethodRange(FlatBufferBuilder builder)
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

	public static Offset<IRollBlockLaunchMethodRange> EndIRollBlockLaunchMethodRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockLaunchMethodRange>(builder.EndTable());
	}

	public IRollBlockLaunchMethodRangeT UnPack()
	{
		IRollBlockLaunchMethodRangeT rollBlockLaunchMethodRangeT = new IRollBlockLaunchMethodRangeT();
		UnPackTo(rollBlockLaunchMethodRangeT);
		return rollBlockLaunchMethodRangeT;
	}

	public void UnPackTo(IRollBlockLaunchMethodRangeT _o)
	{
		_o.Type = Type;
		_o.TargetId = TargetId;
	}

	public static Offset<IRollBlockLaunchMethodRange> Pack(FlatBufferBuilder builder, IRollBlockLaunchMethodRangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockLaunchMethodRange(builder, _o.Type, _o.TargetId);
	}
}
