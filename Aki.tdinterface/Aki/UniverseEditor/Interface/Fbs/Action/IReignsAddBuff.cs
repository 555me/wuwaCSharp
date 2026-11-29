using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsAddBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffId
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IReignsAddBuff GetRootAsIReignsAddBuff(ByteBuffer _bb)
	{
		return GetRootAsIReignsAddBuff(_bb, default);
	}

	public static IReignsAddBuff GetRootAsIReignsAddBuff(ByteBuffer _bb, IReignsAddBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsAddBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReignsAddBuff> CreateIReignsAddBuff(FlatBufferBuilder builder, int BuffId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBuffId(builder, BuffId);
		return EndIReignsAddBuff(builder);
	}

	public static void StartIReignsAddBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBuffId(FlatBufferBuilder builder, int buffId)
	{
		builder.AddInt(0, buffId, 0);
	}

	public static Offset<IReignsAddBuff> EndIReignsAddBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsAddBuff>(builder.EndTable());
	}

	public IReignsAddBuffT UnPack()
	{
		IReignsAddBuffT reignsAddBuffT = new IReignsAddBuffT();
		UnPackTo(reignsAddBuffT);
		return reignsAddBuffT;
	}

	public void UnPackTo(IReignsAddBuffT _o)
	{
		_o.BuffId = BuffId;
	}

	public static Offset<IReignsAddBuff> Pack(FlatBufferBuilder builder, IReignsAddBuffT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReignsAddBuff(builder, _o.BuffId);
	}
}
