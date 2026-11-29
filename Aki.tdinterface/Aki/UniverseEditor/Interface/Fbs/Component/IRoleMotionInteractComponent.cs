using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoleMotionInteractComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPetalGrabRoleMotionInteract? MotionInteractConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPetalGrabRoleMotionInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IRoleMotionInteractComponent GetRootAsIRoleMotionInteractComponent(ByteBuffer _bb)
	{
		return GetRootAsIRoleMotionInteractComponent(_bb, default);
	}

	public static IRoleMotionInteractComponent GetRootAsIRoleMotionInteractComponent(ByteBuffer _bb, IRoleMotionInteractComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleMotionInteractComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleMotionInteractComponent> CreateIRoleMotionInteractComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IPetalGrabRoleMotionInteract> MotionInteractConfigOffset = default(Offset<IPetalGrabRoleMotionInteract>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMotionInteractConfig(builder, MotionInteractConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIRoleMotionInteractComponent(builder);
	}

	public static void StartIRoleMotionInteractComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMotionInteractConfig(FlatBufferBuilder builder, Offset<IPetalGrabRoleMotionInteract> motionInteractConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, motionInteractConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IRoleMotionInteractComponent> EndIRoleMotionInteractComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleMotionInteractComponent>(builder.EndTable());
	}

	public IRoleMotionInteractComponentT UnPack()
	{
		IRoleMotionInteractComponentT roleMotionInteractComponentT = new IRoleMotionInteractComponentT();
		UnPackTo(roleMotionInteractComponentT);
		return roleMotionInteractComponentT;
	}

	public void UnPackTo(IRoleMotionInteractComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MotionInteractConfig = (MotionInteractConfig.HasValue ? MotionInteractConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRoleMotionInteractComponent> Pack(FlatBufferBuilder builder, IRoleMotionInteractComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPetalGrabRoleMotionInteract> motionInteractConfigOffset = ((_o.MotionInteractConfig == null) ? default(Offset<IPetalGrabRoleMotionInteract>) : IPetalGrabRoleMotionInteract.Pack(builder, _o.MotionInteractConfig));
		return CreateIRoleMotionInteractComponent(builder, _o.Disabled, motionInteractConfigOffset, _o.NullMask);
	}
}
