using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseWalkingOverlayMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public static ICloseWalkingOverlayMontage GetRootAsICloseWalkingOverlayMontage(ByteBuffer _bb)
	{
		return GetRootAsICloseWalkingOverlayMontage(_bb, default);
	}

	public static ICloseWalkingOverlayMontage GetRootAsICloseWalkingOverlayMontage(ByteBuffer _bb, ICloseWalkingOverlayMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseWalkingOverlayMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICloseWalkingOverlayMontage> CreateICloseWalkingOverlayMontage(FlatBufferBuilder builder, int EntityId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityId(builder, EntityId);
		return EndICloseWalkingOverlayMontage(builder);
	}

	public static void StartICloseWalkingOverlayMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static Offset<ICloseWalkingOverlayMontage> EndICloseWalkingOverlayMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICloseWalkingOverlayMontage>(builder.EndTable());
	}

	public ICloseWalkingOverlayMontageT UnPack()
	{
		ICloseWalkingOverlayMontageT closeWalkingOverlayMontageT = new ICloseWalkingOverlayMontageT();
		UnPackTo(closeWalkingOverlayMontageT);
		return closeWalkingOverlayMontageT;
	}

	public void UnPackTo(ICloseWalkingOverlayMontageT _o)
	{
		_o.EntityId = EntityId;
	}

	public static Offset<ICloseWalkingOverlayMontage> Pack(FlatBufferBuilder builder, ICloseWalkingOverlayMontageT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICloseWalkingOverlayMontage(builder, _o.EntityId);
	}
}
