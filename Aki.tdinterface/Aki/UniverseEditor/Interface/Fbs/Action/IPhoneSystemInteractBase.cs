using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneSystemInteractBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneSystemInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneSystemInteractType.SendPhoneMessage;
			}
			return (EPhoneSystemInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhoneSystemInteractBase GetRootAsIPhoneSystemInteractBase(ByteBuffer _bb)
	{
		return GetRootAsIPhoneSystemInteractBase(_bb, default);
	}

	public static IPhoneSystemInteractBase GetRootAsIPhoneSystemInteractBase(ByteBuffer _bb, IPhoneSystemInteractBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneSystemInteractBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneSystemInteractBase> CreateIPhoneSystemInteractBase(FlatBufferBuilder builder, EPhoneSystemInteractType Type = EPhoneSystemInteractType.SendPhoneMessage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhoneSystemInteractBase(builder);
	}

	public static void StartIPhoneSystemInteractBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneSystemInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhoneSystemInteractBase> EndIPhoneSystemInteractBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneSystemInteractBase>(builder.EndTable());
	}

	public IPhoneSystemInteractBaseT UnPack()
	{
		IPhoneSystemInteractBaseT phoneSystemInteractBaseT = new IPhoneSystemInteractBaseT();
		UnPackTo(phoneSystemInteractBaseT);
		return phoneSystemInteractBaseT;
	}

	public void UnPackTo(IPhoneSystemInteractBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhoneSystemInteractBase> Pack(FlatBufferBuilder builder, IPhoneSystemInteractBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneSystemInteractBase(builder, _o.Type);
	}
}
