using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientFollowShooterLeisureInteract : IFlatbufferObject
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

	public TClientFollowShooterLeisureType InteractTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientFollowShooterLeisureType.NONE;
			}
			return (TClientFollowShooterLeisureType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientFollowShooterLeisureInteract GetRootAsIClientFollowShooterLeisureInteract(ByteBuffer _bb)
	{
		return GetRootAsIClientFollowShooterLeisureInteract(_bb, default);
	}

	public static IClientFollowShooterLeisureInteract GetRootAsIClientFollowShooterLeisureInteract(ByteBuffer _bb, IClientFollowShooterLeisureInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientFollowShooterLeisureInteract __assign(int _i, ByteBuffer _bb)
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

	public IClientFollowShooterPlayAnimation InteractTypeAsIClientFollowShooterPlayAnimation()
	{
		return this.InteractType<IClientFollowShooterPlayAnimation>().Value;
	}

	public IClientFollowShooterPlaySkill InteractTypeAsIClientFollowShooterPlaySkill()
	{
		return this.InteractType<IClientFollowShooterPlaySkill>().Value;
	}

	public IClientFollowShooterResetToPlayer InteractTypeAsIClientFollowShooterResetToPlayer()
	{
		return this.InteractType<IClientFollowShooterResetToPlayer>().Value;
	}

	public static Offset<IClientFollowShooterLeisureInteract> CreateIClientFollowShooterLeisureInteract(FlatBufferBuilder builder, int Id = 0, TClientFollowShooterLeisureType InteractType_type = TClientFollowShooterLeisureType.NONE, int InteractTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInteractType(builder, InteractTypeOffset);
		AddId(builder, Id);
		AddInteractTypeType(builder, InteractType_type);
		return EndIClientFollowShooterLeisureInteract(builder);
	}

	public static void StartIClientFollowShooterLeisureInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TClientFollowShooterLeisureType interactTypeType)
	{
		builder.AddByte(1, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(2, interactTypeOffset, 0);
	}

	public static Offset<IClientFollowShooterLeisureInteract> EndIClientFollowShooterLeisureInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientFollowShooterLeisureInteract>(builder.EndTable());
	}

	public IClientFollowShooterLeisureInteractT UnPack()
	{
		IClientFollowShooterLeisureInteractT clientFollowShooterLeisureInteractT = new IClientFollowShooterLeisureInteractT();
		UnPackTo(clientFollowShooterLeisureInteractT);
		return clientFollowShooterLeisureInteractT;
	}

	public void UnPackTo(IClientFollowShooterLeisureInteractT _o)
	{
		_o.Id = Id;
		_o.InteractType = new TClientFollowShooterLeisureTypeUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TClientFollowShooterLeisureType.IClientFollowShooterPlayAnimation:
			_o.InteractType.Value = (this.InteractType<IClientFollowShooterPlayAnimation>().HasValue ? this.InteractType<IClientFollowShooterPlayAnimation>().Value.UnPack() : null);
			break;
		case TClientFollowShooterLeisureType.IClientFollowShooterPlaySkill:
			_o.InteractType.Value = (this.InteractType<IClientFollowShooterPlaySkill>().HasValue ? this.InteractType<IClientFollowShooterPlaySkill>().Value.UnPack() : null);
			break;
		case TClientFollowShooterLeisureType.IClientFollowShooterResetToPlayer:
			_o.InteractType.Value = (this.InteractType<IClientFollowShooterResetToPlayer>().HasValue ? this.InteractType<IClientFollowShooterResetToPlayer>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientFollowShooterLeisureInteract> Pack(FlatBufferBuilder builder, IClientFollowShooterLeisureInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientFollowShooterLeisureType interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TClientFollowShooterLeisureType.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TClientFollowShooterLeisureTypeUnion.Pack(builder, _o.InteractType) : 0);
		return CreateIClientFollowShooterLeisureInteract(builder, _o.Id, interactType_type, interactTypeOffset);
	}
}
