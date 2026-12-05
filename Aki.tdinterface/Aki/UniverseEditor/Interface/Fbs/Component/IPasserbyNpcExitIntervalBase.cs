using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcExitIntervalBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcExitIntervalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcExitIntervalType.PerNpcRandom;
			}
			return (EPasserbyNpcExitIntervalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcExitIntervalBase GetRootAsIPasserbyNpcExitIntervalBase(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcExitIntervalBase(_bb, default);
	}

	public static IPasserbyNpcExitIntervalBase GetRootAsIPasserbyNpcExitIntervalBase(ByteBuffer _bb, IPasserbyNpcExitIntervalBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcExitIntervalBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcExitIntervalBase> CreateIPasserbyNpcExitIntervalBase(FlatBufferBuilder builder, EPasserbyNpcExitIntervalType Type = EPasserbyNpcExitIntervalType.PerNpcRandom)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPasserbyNpcExitIntervalBase(builder);
	}

	public static void StartIPasserbyNpcExitIntervalBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcExitIntervalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPasserbyNpcExitIntervalBase> EndIPasserbyNpcExitIntervalBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcExitIntervalBase>(builder.EndTable());
	}

	public IPasserbyNpcExitIntervalBaseT UnPack()
	{
		IPasserbyNpcExitIntervalBaseT passerbyNpcExitIntervalBaseT = new IPasserbyNpcExitIntervalBaseT();
		UnPackTo(passerbyNpcExitIntervalBaseT);
		return passerbyNpcExitIntervalBaseT;
	}

	public void UnPackTo(IPasserbyNpcExitIntervalBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPasserbyNpcExitIntervalBase> Pack(FlatBufferBuilder builder, IPasserbyNpcExitIntervalBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcExitIntervalBase(builder, _o.Type);
	}
}
