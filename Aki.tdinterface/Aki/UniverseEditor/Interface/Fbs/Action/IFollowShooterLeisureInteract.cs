using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFollowShooterLeisureInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public TFollowShooterLeisureType InteractTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFollowShooterLeisureType.NONE;
			}
			return (TFollowShooterLeisureType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowShooterLeisureInteract GetRootAsIFollowShooterLeisureInteract(ByteBuffer _bb)
	{
		return GetRootAsIFollowShooterLeisureInteract(_bb, default);
	}

	public static IFollowShooterLeisureInteract GetRootAsIFollowShooterLeisureInteract(ByteBuffer _bb, IFollowShooterLeisureInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowShooterLeisureInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFollowShooterLeaveThrowInteractionPoint InteractTypeAsIFollowShooterLeaveThrowInteractionPoint()
	{
		return this.InteractType<IFollowShooterLeaveThrowInteractionPoint>().Value;
	}

	public IFollowShooterResetToPlayer InteractTypeAsIFollowShooterResetToPlayer()
	{
		return this.InteractType<IFollowShooterResetToPlayer>().Value;
	}

	public static Offset<IFollowShooterLeisureInteract> CreateIFollowShooterLeisureInteract(FlatBufferBuilder builder, int Id = 0, TFollowShooterLeisureType InteractType_type = TFollowShooterLeisureType.NONE, int InteractTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInteractType(builder, InteractTypeOffset);
		AddId(builder, Id);
		AddInteractTypeType(builder, InteractType_type);
		return EndIFollowShooterLeisureInteract(builder);
	}

	public static void StartIFollowShooterLeisureInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TFollowShooterLeisureType interactTypeType)
	{
		builder.AddByte(1, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(2, interactTypeOffset, 0);
	}

	public static Offset<IFollowShooterLeisureInteract> EndIFollowShooterLeisureInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowShooterLeisureInteract>(builder.EndTable());
	}

	public IFollowShooterLeisureInteractT UnPack()
	{
		IFollowShooterLeisureInteractT followShooterLeisureInteractT = new IFollowShooterLeisureInteractT();
		UnPackTo(followShooterLeisureInteractT);
		return followShooterLeisureInteractT;
	}

	public void UnPackTo(IFollowShooterLeisureInteractT _o)
	{
		_o.Id = Id;
		_o.InteractType = new TFollowShooterLeisureTypeUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TFollowShooterLeisureType.IFollowShooterLeaveThrowInteractionPoint:
			_o.InteractType.Value = (this.InteractType<IFollowShooterLeaveThrowInteractionPoint>().HasValue ? this.InteractType<IFollowShooterLeaveThrowInteractionPoint>().Value.UnPack() : null);
			break;
		case TFollowShooterLeisureType.IFollowShooterResetToPlayer:
			_o.InteractType.Value = (this.InteractType<IFollowShooterResetToPlayer>().HasValue ? this.InteractType<IFollowShooterResetToPlayer>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFollowShooterLeisureInteract> Pack(FlatBufferBuilder builder, IFollowShooterLeisureInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFollowShooterLeisureType interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TFollowShooterLeisureType.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TFollowShooterLeisureTypeUnion.Pack(builder, _o.InteractType) : 0);
		return CreateIFollowShooterLeisureInteract(builder, _o.Id, interactType_type, interactTypeOffset);
	}
}
