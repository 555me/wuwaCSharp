using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaterStagnationActorConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SeqRefEntity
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

	public static IWaterStagnationActorConfig GetRootAsIWaterStagnationActorConfig(ByteBuffer _bb)
	{
		return GetRootAsIWaterStagnationActorConfig(_bb, default);
	}

	public static IWaterStagnationActorConfig GetRootAsIWaterStagnationActorConfig(ByteBuffer _bb, IWaterStagnationActorConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaterStagnationActorConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaterStagnationActorConfig> CreateIWaterStagnationActorConfig(FlatBufferBuilder builder, int SeqRefEntity = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSeqRefEntity(builder, SeqRefEntity);
		return EndIWaterStagnationActorConfig(builder);
	}

	public static void StartIWaterStagnationActorConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSeqRefEntity(FlatBufferBuilder builder, int seqRefEntity)
	{
		builder.AddInt(0, seqRefEntity, 0);
	}

	public static Offset<IWaterStagnationActorConfig> EndIWaterStagnationActorConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaterStagnationActorConfig>(builder.EndTable());
	}

	public IWaterStagnationActorConfigT UnPack()
	{
		IWaterStagnationActorConfigT waterStagnationActorConfigT = new IWaterStagnationActorConfigT();
		UnPackTo(waterStagnationActorConfigT);
		return waterStagnationActorConfigT;
	}

	public void UnPackTo(IWaterStagnationActorConfigT _o)
	{
		_o.SeqRefEntity = SeqRefEntity;
	}

	public static Offset<IWaterStagnationActorConfig> Pack(FlatBufferBuilder builder, IWaterStagnationActorConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWaterStagnationActorConfig(builder, _o.SeqRefEntity);
	}
}
