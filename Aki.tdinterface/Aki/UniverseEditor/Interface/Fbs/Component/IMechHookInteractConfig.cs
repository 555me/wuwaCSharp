using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMechHookInteractConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMechHookInteractType InteractTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMechHookInteractType.NONE;
			}
			return (TMechHookInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IMechHookAcceleration? MechHookAcceleration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMechHookAcceleration).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInteractSectorRange? SectorRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractSectorRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Radius
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NonInteractiveInnerRadius
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechHookInteractConfig GetRootAsIMechHookInteractConfig(ByteBuffer _bb)
	{
		return GetRootAsIMechHookInteractConfig(_bb, default);
	}

	public static IMechHookInteractConfig GetRootAsIMechHookInteractConfig(ByteBuffer _bb, IMechHookInteractConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechHookInteractConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechBurrowHookInteract InteractTypeAsIMechBurrowHookInteract()
	{
		return this.InteractType<IMechBurrowHookInteract>().Value;
	}

	public IMechFixedPointHookInteract InteractTypeAsIMechFixedPointHookInteract()
	{
		return this.InteractType<IMechFixedPointHookInteract>().Value;
	}

	public IMechPullHookInteract InteractTypeAsIMechPullHookInteract()
	{
		return this.InteractType<IMechPullHookInteract>().Value;
	}

	public static Offset<IMechHookInteractConfig> CreateIMechHookInteractConfig(FlatBufferBuilder builder, TMechHookInteractType InteractType_type = TMechHookInteractType.NONE, int InteractTypeOffset = 0, Offset<IMechHookAcceleration> MechHookAccelerationOffset = default(Offset<IMechHookAcceleration>), Offset<IInteractSectorRange> SectorRangeOffset = default(Offset<IInteractSectorRange>), float Radius = 0f, float NonInteractiveInnerRadius = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddNonInteractiveInnerRadius(builder, NonInteractiveInnerRadius);
		AddRadius(builder, Radius);
		AddSectorRange(builder, SectorRangeOffset);
		AddMechHookAcceleration(builder, MechHookAccelerationOffset);
		AddInteractType(builder, InteractTypeOffset);
		AddNullMask(builder, NullMask);
		AddInteractTypeType(builder, InteractType_type);
		return EndIMechHookInteractConfig(builder);
	}

	public static void StartIMechHookInteractConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TMechHookInteractType interactTypeType)
	{
		builder.AddByte(0, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(1, interactTypeOffset, 0);
	}

	public static void AddMechHookAcceleration(FlatBufferBuilder builder, Offset<IMechHookAcceleration> mechHookAccelerationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, mechHookAccelerationOffset.Value, 0);
	}

	public static void AddSectorRange(FlatBufferBuilder builder, Offset<IInteractSectorRange> sectorRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, sectorRangeOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(4, radius, 0.0);
	}

	public static void AddNonInteractiveInnerRadius(FlatBufferBuilder builder, float nonInteractiveInnerRadius)
	{
		builder.AddFloat(5, nonInteractiveInnerRadius, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IMechHookInteractConfig> EndIMechHookInteractConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechHookInteractConfig>(builder.EndTable());
	}

	public IMechHookInteractConfigT UnPack()
	{
		IMechHookInteractConfigT mechHookInteractConfigT = new IMechHookInteractConfigT();
		UnPackTo(mechHookInteractConfigT);
		return mechHookInteractConfigT;
	}

	public void UnPackTo(IMechHookInteractConfigT _o)
	{
		_o.InteractType = new TMechHookInteractTypeUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TMechHookInteractType.IMechBurrowHookInteract:
			_o.InteractType.Value = (this.InteractType<IMechBurrowHookInteract>().HasValue ? this.InteractType<IMechBurrowHookInteract>().Value.UnPack() : null);
			break;
		case TMechHookInteractType.IMechFixedPointHookInteract:
			_o.InteractType.Value = (this.InteractType<IMechFixedPointHookInteract>().HasValue ? this.InteractType<IMechFixedPointHookInteract>().Value.UnPack() : null);
			break;
		case TMechHookInteractType.IMechPullHookInteract:
			_o.InteractType.Value = (this.InteractType<IMechPullHookInteract>().HasValue ? this.InteractType<IMechPullHookInteract>().Value.UnPack() : null);
			break;
		}
		_o.MechHookAcceleration = (MechHookAcceleration.HasValue ? MechHookAcceleration.Value.UnPack() : null);
		_o.SectorRange = (SectorRange.HasValue ? SectorRange.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.NonInteractiveInnerRadius = NonInteractiveInnerRadius;
		_o.NullMask = NullMask;
	}

	public static Offset<IMechHookInteractConfig> Pack(FlatBufferBuilder builder, IMechHookInteractConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMechHookInteractType interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TMechHookInteractType.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TMechHookInteractTypeUnion.Pack(builder, _o.InteractType) : 0);
		Offset<IMechHookAcceleration> mechHookAccelerationOffset = ((_o.MechHookAcceleration == null) ? default(Offset<IMechHookAcceleration>) : IMechHookAcceleration.Pack(builder, _o.MechHookAcceleration));
		Offset<IInteractSectorRange> sectorRangeOffset = ((_o.SectorRange == null) ? default(Offset<IInteractSectorRange>) : IInteractSectorRange.Pack(builder, _o.SectorRange));
		return CreateIMechHookInteractConfig(builder, interactType_type, interactTypeOffset, mechHookAccelerationOffset, sectorRangeOffset, _o.Radius, _o.NonInteractiveInnerRadius, _o.NullMask);
	}
}
