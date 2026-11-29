using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RecallId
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

	public static IRecallConfig GetRootAsIRecallConfig(ByteBuffer _bb)
	{
		return GetRootAsIRecallConfig(_bb, default);
	}

	public static IRecallConfig GetRootAsIRecallConfig(ByteBuffer _bb, IRecallConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRecallConfig> CreateIRecallConfig(FlatBufferBuilder builder, int RecallId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRecallId(builder, RecallId);
		return EndIRecallConfig(builder);
	}

	public static void StartIRecallConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRecallId(FlatBufferBuilder builder, int recallId)
	{
		builder.AddInt(0, recallId, 0);
	}

	public static Offset<IRecallConfig> EndIRecallConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallConfig>(builder.EndTable());
	}

	public IRecallConfigT UnPack()
	{
		IRecallConfigT recallConfigT = new IRecallConfigT();
		UnPackTo(recallConfigT);
		return recallConfigT;
	}

	public void UnPackTo(IRecallConfigT _o)
	{
		_o.RecallId = RecallId;
	}

	public static Offset<IRecallConfig> Pack(FlatBufferBuilder builder, IRecallConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRecallConfig(builder, _o.RecallId);
	}
}
