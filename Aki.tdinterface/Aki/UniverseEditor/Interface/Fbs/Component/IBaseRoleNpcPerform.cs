using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBaseRoleNpcPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcType.BaseRoleNpc;
			}
			return (ESpecialNpcType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBaseRoleNpcPerform GetRootAsIBaseRoleNpcPerform(ByteBuffer _bb)
	{
		return GetRootAsIBaseRoleNpcPerform(_bb, default);
	}

	public static IBaseRoleNpcPerform GetRootAsIBaseRoleNpcPerform(ByteBuffer _bb, IBaseRoleNpcPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseRoleNpcPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBaseRoleNpcPerform> CreateIBaseRoleNpcPerform(FlatBufferBuilder builder, ESpecialNpcType Type = ESpecialNpcType.BaseRoleNpc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBaseRoleNpcPerform(builder);
	}

	public static void StartIBaseRoleNpcPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBaseRoleNpcPerform> EndIBaseRoleNpcPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseRoleNpcPerform>(builder.EndTable());
	}

	public IBaseRoleNpcPerformT UnPack()
	{
		IBaseRoleNpcPerformT baseRoleNpcPerformT = new IBaseRoleNpcPerformT();
		UnPackTo(baseRoleNpcPerformT);
		return baseRoleNpcPerformT;
	}

	public void UnPackTo(IBaseRoleNpcPerformT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBaseRoleNpcPerform> Pack(FlatBufferBuilder builder, IBaseRoleNpcPerformT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBaseRoleNpcPerform(builder, _o.Type);
	}
}
