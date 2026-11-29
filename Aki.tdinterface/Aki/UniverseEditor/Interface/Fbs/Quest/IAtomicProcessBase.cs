using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAtomicProcessBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAtomicProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAtomicProcess.StoveCoreFall;
			}
			return (EAtomicProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAtomicProcessBase GetRootAsIAtomicProcessBase(ByteBuffer _bb)
	{
		return GetRootAsIAtomicProcessBase(_bb, default);
	}

	public static IAtomicProcessBase GetRootAsIAtomicProcessBase(ByteBuffer _bb, IAtomicProcessBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAtomicProcessBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAtomicProcessBase> CreateIAtomicProcessBase(FlatBufferBuilder builder, EAtomicProcess Type = EAtomicProcess.StoveCoreFall)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAtomicProcessBase(builder);
	}

	public static void StartIAtomicProcessBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAtomicProcess type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAtomicProcessBase> EndIAtomicProcessBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAtomicProcessBase>(builder.EndTable());
	}

	public IAtomicProcessBaseT UnPack()
	{
		IAtomicProcessBaseT atomicProcessBaseT = new IAtomicProcessBaseT();
		UnPackTo(atomicProcessBaseT);
		return atomicProcessBaseT;
	}

	public void UnPackTo(IAtomicProcessBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAtomicProcessBase> Pack(FlatBufferBuilder builder, IAtomicProcessBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAtomicProcessBase(builder, _o.Type);
	}
}
