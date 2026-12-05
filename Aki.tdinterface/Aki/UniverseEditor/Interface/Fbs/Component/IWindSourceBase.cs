using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindSourceBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWindSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWindSourceType.Directional;
			}
			return (EWindSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWindSourceBase GetRootAsIWindSourceBase(ByteBuffer _bb)
	{
		return GetRootAsIWindSourceBase(_bb, default);
	}

	public static IWindSourceBase GetRootAsIWindSourceBase(ByteBuffer _bb, IWindSourceBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindSourceBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWindSourceBase> CreateIWindSourceBase(FlatBufferBuilder builder, EWindSourceType Type = EWindSourceType.Directional)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWindSourceBase(builder);
	}

	public static void StartIWindSourceBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWindSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWindSourceBase> EndIWindSourceBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindSourceBase>(builder.EndTable());
	}

	public IWindSourceBaseT UnPack()
	{
		IWindSourceBaseT windSourceBaseT = new IWindSourceBaseT();
		UnPackTo(windSourceBaseT);
		return windSourceBaseT;
	}

	public void UnPackTo(IWindSourceBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWindSourceBase> Pack(FlatBufferBuilder builder, IWindSourceBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWindSourceBase(builder, _o.Type);
	}
}
