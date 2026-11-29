using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2PosCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RangeEntity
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

	public static ITakePhoto2PosCondition GetRootAsITakePhoto2PosCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2PosCondition(_bb, default);
	}

	public static ITakePhoto2PosCondition GetRootAsITakePhoto2PosCondition(ByteBuffer _bb, ITakePhoto2PosCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2PosCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2PosCondition> CreateITakePhoto2PosCondition(FlatBufferBuilder builder, int RangeEntity = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRangeEntity(builder, RangeEntity);
		return EndITakePhoto2PosCondition(builder);
	}

	public static void StartITakePhoto2PosCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRangeEntity(FlatBufferBuilder builder, int rangeEntity)
	{
		builder.AddInt(0, rangeEntity, 0);
	}

	public static Offset<ITakePhoto2PosCondition> EndITakePhoto2PosCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2PosCondition>(builder.EndTable());
	}

	public ITakePhoto2PosConditionT UnPack()
	{
		ITakePhoto2PosConditionT takePhoto2PosConditionT = new ITakePhoto2PosConditionT();
		UnPackTo(takePhoto2PosConditionT);
		return takePhoto2PosConditionT;
	}

	public void UnPackTo(ITakePhoto2PosConditionT _o)
	{
		_o.RangeEntity = RangeEntity;
	}

	public static Offset<ITakePhoto2PosCondition> Pack(FlatBufferBuilder builder, ITakePhoto2PosConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2PosCondition(builder, _o.RangeEntity);
	}
}
