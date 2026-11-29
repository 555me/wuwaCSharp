using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEnableSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableSystemConfig GetRootAsIEnableSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIEnableSystemConfig(_bb, default);
	}

	public static IEnableSystemConfig GetRootAsIEnableSystemConfig(ByteBuffer _bb, IEnableSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableSystemConfig> CreateIEnableSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnableSystemConfig(builder);
	}

	public static void StartIEnableSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnableSystemConfig> EndIEnableSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSystemConfig>(builder.EndTable());
	}

	public IEnableSystemConfigT UnPack()
	{
		IEnableSystemConfigT enableSystemConfigT = new IEnableSystemConfigT();
		UnPackTo(enableSystemConfigT);
		return enableSystemConfigT;
	}

	public void UnPackTo(IEnableSystemConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnableSystemConfig> Pack(FlatBufferBuilder builder, IEnableSystemConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableSystemConfig(builder, _o.Type);
	}
}
