using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoleInhalation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInhalationPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInhalationPerformanceType.Role;
			}
			return (EInhalationPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleInhalation GetRootAsIRoleInhalation(ByteBuffer _bb)
	{
		return GetRootAsIRoleInhalation(_bb, default);
	}

	public static IRoleInhalation GetRootAsIRoleInhalation(ByteBuffer _bb, IRoleInhalation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleInhalation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleInhalation> CreateIRoleInhalation(FlatBufferBuilder builder, EInhalationPerformanceType Type = EInhalationPerformanceType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleInhalation(builder);
	}

	public static void StartIRoleInhalation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInhalationPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleInhalation> EndIRoleInhalation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleInhalation>(builder.EndTable());
	}

	public IRoleInhalationT UnPack()
	{
		IRoleInhalationT roleInhalationT = new IRoleInhalationT();
		UnPackTo(roleInhalationT);
		return roleInhalationT;
	}

	public void UnPackTo(IRoleInhalationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleInhalation> Pack(FlatBufferBuilder builder, IRoleInhalationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleInhalation(builder, _o.Type);
	}
}
