using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBossPilingRandomBuff : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BuffPoolId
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

	public static IBossPilingRandomBuff GetRootAsIBossPilingRandomBuff(ByteBuffer _bb)
	{
		return GetRootAsIBossPilingRandomBuff(_bb, default);
	}

	public static IBossPilingRandomBuff GetRootAsIBossPilingRandomBuff(ByteBuffer _bb, IBossPilingRandomBuff obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossPilingRandomBuff __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBossPilingRandomBuff> CreateIBossPilingRandomBuff(FlatBufferBuilder builder, int BuffPoolId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddBuffPoolId(builder, BuffPoolId);
		return EndIBossPilingRandomBuff(builder);
	}

	public static void StartIBossPilingRandomBuff(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddBuffPoolId(FlatBufferBuilder builder, int buffPoolId)
	{
		builder.AddInt(0, buffPoolId, 0);
	}

	public static Offset<IBossPilingRandomBuff> EndIBossPilingRandomBuff(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBossPilingRandomBuff>(builder.EndTable());
	}

	public IBossPilingRandomBuffT UnPack()
	{
		IBossPilingRandomBuffT bossPilingRandomBuffT = new IBossPilingRandomBuffT();
		UnPackTo(bossPilingRandomBuffT);
		return bossPilingRandomBuffT;
	}

	public void UnPackTo(IBossPilingRandomBuffT _o)
	{
		_o.BuffPoolId = BuffPoolId;
	}

	public static Offset<IBossPilingRandomBuff> Pack(FlatBufferBuilder builder, IBossPilingRandomBuffT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBossPilingRandomBuff(builder, _o.BuffPoolId);
	}
}
