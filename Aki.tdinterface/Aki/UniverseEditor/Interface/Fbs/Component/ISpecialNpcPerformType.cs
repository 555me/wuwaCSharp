using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpecialNpcPerformType : IFlatbufferObject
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

	public static ISpecialNpcPerformType GetRootAsISpecialNpcPerformType(ByteBuffer _bb)
	{
		return GetRootAsISpecialNpcPerformType(_bb, default);
	}

	public static ISpecialNpcPerformType GetRootAsISpecialNpcPerformType(ByteBuffer _bb, ISpecialNpcPerformType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpecialNpcPerformType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpecialNpcPerformType> CreateISpecialNpcPerformType(FlatBufferBuilder builder, ESpecialNpcType Type = ESpecialNpcType.BaseRoleNpc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpecialNpcPerformType(builder);
	}

	public static void StartISpecialNpcPerformType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialNpcType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpecialNpcPerformType> EndISpecialNpcPerformType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpecialNpcPerformType>(builder.EndTable());
	}

	public ISpecialNpcPerformTypeT UnPack()
	{
		ISpecialNpcPerformTypeT specialNpcPerformTypeT = new ISpecialNpcPerformTypeT();
		UnPackTo(specialNpcPerformTypeT);
		return specialNpcPerformTypeT;
	}

	public void UnPackTo(ISpecialNpcPerformTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpecialNpcPerformType> Pack(FlatBufferBuilder builder, ISpecialNpcPerformTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpecialNpcPerformType(builder, _o.Type);
	}
}
