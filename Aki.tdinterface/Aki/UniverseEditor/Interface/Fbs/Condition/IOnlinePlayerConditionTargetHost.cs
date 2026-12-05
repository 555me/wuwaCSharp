using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IOnlinePlayerConditionTargetHost : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOnlinePlayerConditionTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOnlinePlayerConditionTarget.Host;
			}
			return (EOnlinePlayerConditionTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOnlinePlayerConditionTargetHost GetRootAsIOnlinePlayerConditionTargetHost(ByteBuffer _bb)
	{
		return GetRootAsIOnlinePlayerConditionTargetHost(_bb, default);
	}

	public static IOnlinePlayerConditionTargetHost GetRootAsIOnlinePlayerConditionTargetHost(ByteBuffer _bb, IOnlinePlayerConditionTargetHost obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnlinePlayerConditionTargetHost __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnlinePlayerConditionTargetHost> CreateIOnlinePlayerConditionTargetHost(FlatBufferBuilder builder, EOnlinePlayerConditionTarget Type = EOnlinePlayerConditionTarget.Host)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOnlinePlayerConditionTargetHost(builder);
	}

	public static void StartIOnlinePlayerConditionTargetHost(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOnlinePlayerConditionTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOnlinePlayerConditionTargetHost> EndIOnlinePlayerConditionTargetHost(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnlinePlayerConditionTargetHost>(builder.EndTable());
	}

	public IOnlinePlayerConditionTargetHostT UnPack()
	{
		IOnlinePlayerConditionTargetHostT onlinePlayerConditionTargetHostT = new IOnlinePlayerConditionTargetHostT();
		UnPackTo(onlinePlayerConditionTargetHostT);
		return onlinePlayerConditionTargetHostT;
	}

	public void UnPackTo(IOnlinePlayerConditionTargetHostT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOnlinePlayerConditionTargetHost> Pack(FlatBufferBuilder builder, IOnlinePlayerConditionTargetHostT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnlinePlayerConditionTargetHost(builder, _o.Type);
	}
}
