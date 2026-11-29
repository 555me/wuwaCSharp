using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EResetEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EResetEntityType.TeleControl;
			}
			return (EResetEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetEntityConfig GetRootAsIResetEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIResetEntityConfig(_bb, default);
	}

	public static IResetEntityConfig GetRootAsIResetEntityConfig(ByteBuffer _bb, IResetEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResetEntityConfig> CreateIResetEntityConfig(FlatBufferBuilder builder, EResetEntityType Type = EResetEntityType.TeleControl)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIResetEntityConfig(builder);
	}

	public static void StartIResetEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EResetEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IResetEntityConfig> EndIResetEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetEntityConfig>(builder.EndTable());
	}

	public IResetEntityConfigT UnPack()
	{
		IResetEntityConfigT resetEntityConfigT = new IResetEntityConfigT();
		UnPackTo(resetEntityConfigT);
		return resetEntityConfigT;
	}

	public void UnPackTo(IResetEntityConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IResetEntityConfig> Pack(FlatBufferBuilder builder, IResetEntityConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIResetEntityConfig(builder, _o.Type);
	}
}
