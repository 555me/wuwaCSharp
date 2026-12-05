using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhoneMessageProgressTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneMessageProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneMessageProgressType.CompleteMessage;
			}
			return (EPhoneMessageProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhoneMessageProgressTypeBase GetRootAsIPhoneMessageProgressTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIPhoneMessageProgressTypeBase(_bb, default);
	}

	public static IPhoneMessageProgressTypeBase GetRootAsIPhoneMessageProgressTypeBase(ByteBuffer _bb, IPhoneMessageProgressTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneMessageProgressTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneMessageProgressTypeBase> CreateIPhoneMessageProgressTypeBase(FlatBufferBuilder builder, EPhoneMessageProgressType Type = EPhoneMessageProgressType.CompleteMessage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhoneMessageProgressTypeBase(builder);
	}

	public static void StartIPhoneMessageProgressTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneMessageProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhoneMessageProgressTypeBase> EndIPhoneMessageProgressTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneMessageProgressTypeBase>(builder.EndTable());
	}

	public IPhoneMessageProgressTypeBaseT UnPack()
	{
		IPhoneMessageProgressTypeBaseT phoneMessageProgressTypeBaseT = new IPhoneMessageProgressTypeBaseT();
		UnPackTo(phoneMessageProgressTypeBaseT);
		return phoneMessageProgressTypeBaseT;
	}

	public void UnPackTo(IPhoneMessageProgressTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhoneMessageProgressTypeBase> Pack(FlatBufferBuilder builder, IPhoneMessageProgressTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneMessageProgressTypeBase(builder, _o.Type);
	}
}
