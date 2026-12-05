using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhysHandleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhysHandleLinearDamping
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

	public int PhysHandleAngularStiffness
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhysHandleLinearStiffness
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhysHandleAngularDamping
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IPhysHandleConfig GetRootAsIPhysHandleConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhysHandleConfig(_bb, default);
	}

	public static IPhysHandleConfig GetRootAsIPhysHandleConfig(ByteBuffer _bb, IPhysHandleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhysHandleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhysHandleConfig> CreateIPhysHandleConfig(FlatBufferBuilder builder, int PhysHandleLinearDamping = 0, int PhysHandleAngularStiffness = 0, int PhysHandleLinearStiffness = 0, int PhysHandleAngularDamping = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPhysHandleAngularDamping(builder, PhysHandleAngularDamping);
		AddPhysHandleLinearStiffness(builder, PhysHandleLinearStiffness);
		AddPhysHandleAngularStiffness(builder, PhysHandleAngularStiffness);
		AddPhysHandleLinearDamping(builder, PhysHandleLinearDamping);
		return EndIPhysHandleConfig(builder);
	}

	public static void StartIPhysHandleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPhysHandleLinearDamping(FlatBufferBuilder builder, int physHandleLinearDamping)
	{
		builder.AddInt(0, physHandleLinearDamping, 0);
	}

	public static void AddPhysHandleAngularStiffness(FlatBufferBuilder builder, int physHandleAngularStiffness)
	{
		builder.AddInt(1, physHandleAngularStiffness, 0);
	}

	public static void AddPhysHandleLinearStiffness(FlatBufferBuilder builder, int physHandleLinearStiffness)
	{
		builder.AddInt(2, physHandleLinearStiffness, 0);
	}

	public static void AddPhysHandleAngularDamping(FlatBufferBuilder builder, int physHandleAngularDamping)
	{
		builder.AddInt(3, physHandleAngularDamping, 0);
	}

	public static Offset<IPhysHandleConfig> EndIPhysHandleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhysHandleConfig>(builder.EndTable());
	}

	public IPhysHandleConfigT UnPack()
	{
		IPhysHandleConfigT physHandleConfigT = new IPhysHandleConfigT();
		UnPackTo(physHandleConfigT);
		return physHandleConfigT;
	}

	public void UnPackTo(IPhysHandleConfigT _o)
	{
		_o.PhysHandleLinearDamping = PhysHandleLinearDamping;
		_o.PhysHandleAngularStiffness = PhysHandleAngularStiffness;
		_o.PhysHandleLinearStiffness = PhysHandleLinearStiffness;
		_o.PhysHandleAngularDamping = PhysHandleAngularDamping;
	}

	public static Offset<IPhysHandleConfig> Pack(FlatBufferBuilder builder, IPhysHandleConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhysHandleConfig(builder, _o.PhysHandleLinearDamping, _o.PhysHandleAngularStiffness, _o.PhysHandleLinearStiffness, _o.PhysHandleAngularDamping);
	}
}
