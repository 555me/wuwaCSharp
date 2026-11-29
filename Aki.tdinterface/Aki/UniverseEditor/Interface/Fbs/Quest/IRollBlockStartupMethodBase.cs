using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRollBlockStartupMethodBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockStartupMethodBase GetRootAsIRollBlockStartupMethodBase(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockStartupMethodBase(_bb, default);
	}

	public static IRollBlockStartupMethodBase GetRootAsIRollBlockStartupMethodBase(ByteBuffer _bb, IRollBlockStartupMethodBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockStartupMethodBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockStartupMethodBase> CreateIRollBlockStartupMethodBase(FlatBufferBuilder builder, ERollBlockLaunchMethod Type = ERollBlockLaunchMethod.Interact)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRollBlockStartupMethodBase(builder);
	}

	public static void StartIRollBlockStartupMethodBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockLaunchMethod type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRollBlockStartupMethodBase> EndIRollBlockStartupMethodBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockStartupMethodBase>(builder.EndTable());
	}

	public IRollBlockStartupMethodBaseT UnPack()
	{
		IRollBlockStartupMethodBaseT rollBlockStartupMethodBaseT = new IRollBlockStartupMethodBaseT();
		UnPackTo(rollBlockStartupMethodBaseT);
		return rollBlockStartupMethodBaseT;
	}

	public void UnPackTo(IRollBlockStartupMethodBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRollBlockStartupMethodBase> Pack(FlatBufferBuilder builder, IRollBlockStartupMethodBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockStartupMethodBase(builder, _o.Type);
	}
}
