using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoleMotionInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoleMotionInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoleMotionInteractType.PetalGrab;
			}
			return (ERoleMotionInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleMotionInteractType GetRootAsIRoleMotionInteractType(ByteBuffer _bb)
	{
		return GetRootAsIRoleMotionInteractType(_bb, default);
	}

	public static IRoleMotionInteractType GetRootAsIRoleMotionInteractType(ByteBuffer _bb, IRoleMotionInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleMotionInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleMotionInteractType> CreateIRoleMotionInteractType(FlatBufferBuilder builder, ERoleMotionInteractType Type = ERoleMotionInteractType.PetalGrab)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleMotionInteractType(builder);
	}

	public static void StartIRoleMotionInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleMotionInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleMotionInteractType> EndIRoleMotionInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleMotionInteractType>(builder.EndTable());
	}

	public IRoleMotionInteractTypeT UnPack()
	{
		IRoleMotionInteractTypeT roleMotionInteractTypeT = new IRoleMotionInteractTypeT();
		UnPackTo(roleMotionInteractTypeT);
		return roleMotionInteractTypeT;
	}

	public void UnPackTo(IRoleMotionInteractTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleMotionInteractType> Pack(FlatBufferBuilder builder, IRoleMotionInteractTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleMotionInteractType(builder, _o.Type);
	}
}
