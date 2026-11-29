using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorInitialMontage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMontageId? MontageId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorInitialMontage GetRootAsIActorInitialMontage(ByteBuffer _bb)
	{
		return GetRootAsIActorInitialMontage(_bb, default);
	}

	public static IActorInitialMontage GetRootAsIActorInitialMontage(ByteBuffer _bb, IActorInitialMontage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorInitialMontage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorInitialMontage> CreateIActorInitialMontage(FlatBufferBuilder builder, Offset<IMontageId> MontageIdOffset = default(Offset<IMontageId>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMontageId(builder, MontageIdOffset);
		return EndIActorInitialMontage(builder);
	}

	public static void StartIActorInitialMontage(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMontageId(FlatBufferBuilder builder, Offset<IMontageId> montageIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageIdOffset.Value, 0);
	}

	public static Offset<IActorInitialMontage> EndIActorInitialMontage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorInitialMontage>(builder.EndTable());
	}

	public IActorInitialMontageT UnPack()
	{
		IActorInitialMontageT actorInitialMontageT = new IActorInitialMontageT();
		UnPackTo(actorInitialMontageT);
		return actorInitialMontageT;
	}

	public void UnPackTo(IActorInitialMontageT _o)
	{
		_o.MontageId = (MontageId.HasValue ? MontageId.Value.UnPack() : null);
	}

	public static Offset<IActorInitialMontage> Pack(FlatBufferBuilder builder, IActorInitialMontageT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageIdOffset = ((_o.MontageId == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.MontageId));
		return CreateIActorInitialMontage(builder, montageIdOffset);
	}
}
