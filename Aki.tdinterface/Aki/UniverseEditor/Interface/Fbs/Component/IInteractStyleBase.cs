using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractStyleType.Panorama;
			}
			return (EInteractStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractStyleBase GetRootAsIInteractStyleBase(ByteBuffer _bb)
	{
		return GetRootAsIInteractStyleBase(_bb, default);
	}

	public static IInteractStyleBase GetRootAsIInteractStyleBase(ByteBuffer _bb, IInteractStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractStyleBase> CreateIInteractStyleBase(FlatBufferBuilder builder, EInteractStyleType Type = EInteractStyleType.Panorama)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractStyleBase(builder);
	}

	public static void StartIInteractStyleBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractStyleBase> EndIInteractStyleBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractStyleBase>(builder.EndTable());
	}

	public IInteractStyleBaseT UnPack()
	{
		IInteractStyleBaseT interactStyleBaseT = new IInteractStyleBaseT();
		UnPackTo(interactStyleBaseT);
		return interactStyleBaseT;
	}

	public void UnPackTo(IInteractStyleBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractStyleBase> Pack(FlatBufferBuilder builder, IInteractStyleBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractStyleBase(builder, _o.Type);
	}
}
