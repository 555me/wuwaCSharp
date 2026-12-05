using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ISetAllRoleToGraduate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAllRoleToGraduate GetRootAsISetAllRoleToGraduate(ByteBuffer _bb)
	{
		return GetRootAsISetAllRoleToGraduate(_bb, default);
	}

	public static ISetAllRoleToGraduate GetRootAsISetAllRoleToGraduate(ByteBuffer _bb, ISetAllRoleToGraduate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAllRoleToGraduate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetAllRoleToGraduate> CreateISetAllRoleToGraduate(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetAllRoleToGraduate(builder);
	}

	public static void StartISetAllRoleToGraduate(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetAllRoleToGraduate> EndISetAllRoleToGraduate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAllRoleToGraduate>(builder.EndTable());
	}

	public ISetAllRoleToGraduateT UnPack()
	{
		ISetAllRoleToGraduateT setAllRoleToGraduateT = new ISetAllRoleToGraduateT();
		UnPackTo(setAllRoleToGraduateT);
		return setAllRoleToGraduateT;
	}

	public void UnPackTo(ISetAllRoleToGraduateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetAllRoleToGraduate> Pack(FlatBufferBuilder builder, ISetAllRoleToGraduateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetAllRoleToGraduate(builder, _o.Type);
	}
}
