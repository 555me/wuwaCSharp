using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IControlElementalBoxTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControlElementalBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControlElementalBoxType.Capture;
			}
			return (EControlElementalBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IControlElementalBoxTypeBase GetRootAsIControlElementalBoxTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIControlElementalBoxTypeBase(_bb, default);
	}

	public static IControlElementalBoxTypeBase GetRootAsIControlElementalBoxTypeBase(ByteBuffer _bb, IControlElementalBoxTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IControlElementalBoxTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IControlElementalBoxTypeBase> CreateIControlElementalBoxTypeBase(FlatBufferBuilder builder, EControlElementalBoxType Type = EControlElementalBoxType.Capture)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIControlElementalBoxTypeBase(builder);
	}

	public static void StartIControlElementalBoxTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EControlElementalBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IControlElementalBoxTypeBase> EndIControlElementalBoxTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IControlElementalBoxTypeBase>(builder.EndTable());
	}

	public IControlElementalBoxTypeBaseT UnPack()
	{
		IControlElementalBoxTypeBaseT controlElementalBoxTypeBaseT = new IControlElementalBoxTypeBaseT();
		UnPackTo(controlElementalBoxTypeBaseT);
		return controlElementalBoxTypeBaseT;
	}

	public void UnPackTo(IControlElementalBoxTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IControlElementalBoxTypeBase> Pack(FlatBufferBuilder builder, IControlElementalBoxTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIControlElementalBoxTypeBase(builder, _o.Type);
	}
}
