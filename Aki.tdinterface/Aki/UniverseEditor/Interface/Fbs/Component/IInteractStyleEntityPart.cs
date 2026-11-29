using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractStyleEntityPart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractStyleType.Panorama;
			}
			return (EInteractStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TInteractEntityPartBind BindType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInteractEntityPartBind.NONE;
			}
			return (TInteractEntityPartBind)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float ShowAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float TriggerAngle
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractStyleEntityPart GetRootAsIInteractStyleEntityPart(ByteBuffer _bb)
	{
		return GetRootAsIInteractStyleEntityPart(_bb, default);
	}

	public static IInteractStyleEntityPart GetRootAsIInteractStyleEntityPart(ByteBuffer _bb, IInteractStyleEntityPart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractStyleEntityPart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Bind<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractEntityPartModelBind BindAsIInteractEntityPartModelBind()
	{
		return this.Bind<IInteractEntityPartModelBind>().Value;
	}

	public IInteractEntityPartPrefabBind BindAsIInteractEntityPartPrefabBind()
	{
		return this.Bind<IInteractEntityPartPrefabBind>().Value;
	}

	public static Offset<IInteractStyleEntityPart> CreateIInteractStyleEntityPart(FlatBufferBuilder builder, EInteractStyleType Type = EInteractStyleType.Panorama, TInteractEntityPartBind Bind_type = TInteractEntityPartBind.NONE, int BindOffset = 0, float ShowAngle = 0f, float TriggerAngle = 0f)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTriggerAngle(builder, TriggerAngle);
		AddShowAngle(builder, ShowAngle);
		AddBind(builder, BindOffset);
		AddBindType(builder, Bind_type);
		AddType(builder, Type);
		return EndIInteractStyleEntityPart(builder);
	}

	public static void StartIInteractStyleEntityPart(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBindType(FlatBufferBuilder builder, TInteractEntityPartBind bindType)
	{
		builder.AddByte(1, (byte)bindType, (byte)0);
	}

	public static void AddBind(FlatBufferBuilder builder, int bindOffset)
	{
		builder.AddOffset(2, bindOffset, 0);
	}

	public static void AddShowAngle(FlatBufferBuilder builder, float showAngle)
	{
		builder.AddFloat(3, showAngle, 0.0);
	}

	public static void AddTriggerAngle(FlatBufferBuilder builder, float triggerAngle)
	{
		builder.AddFloat(4, triggerAngle, 0.0);
	}

	public static Offset<IInteractStyleEntityPart> EndIInteractStyleEntityPart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractStyleEntityPart>(builder.EndTable());
	}

	public IInteractStyleEntityPartT UnPack()
	{
		IInteractStyleEntityPartT interactStyleEntityPartT = new IInteractStyleEntityPartT();
		UnPackTo(interactStyleEntityPartT);
		return interactStyleEntityPartT;
	}

	public void UnPackTo(IInteractStyleEntityPartT _o)
	{
		_o.Type = Type;
		_o.Bind = new TInteractEntityPartBindUnion();
		_o.Bind.Type = BindType;
		switch (BindType)
		{
		case TInteractEntityPartBind.IInteractEntityPartModelBind:
			_o.Bind.Value = (this.Bind<IInteractEntityPartModelBind>().HasValue ? this.Bind<IInteractEntityPartModelBind>().Value.UnPack() : null);
			break;
		case TInteractEntityPartBind.IInteractEntityPartPrefabBind:
			_o.Bind.Value = (this.Bind<IInteractEntityPartPrefabBind>().HasValue ? this.Bind<IInteractEntityPartPrefabBind>().Value.UnPack() : null);
			break;
		}
		_o.ShowAngle = ShowAngle;
		_o.TriggerAngle = TriggerAngle;
	}

	public static Offset<IInteractStyleEntityPart> Pack(FlatBufferBuilder builder, IInteractStyleEntityPartT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TInteractEntityPartBind bind_type = ((_o.Bind != null) ? _o.Bind.Type : TInteractEntityPartBind.NONE);
		int bindOffset = ((_o.Bind != null) ? TInteractEntityPartBindUnion.Pack(builder, _o.Bind) : 0);
		return CreateIInteractStyleEntityPart(builder, _o.Type, bind_type, bindOffset, _o.ShowAngle, _o.TriggerAngle);
	}
}
