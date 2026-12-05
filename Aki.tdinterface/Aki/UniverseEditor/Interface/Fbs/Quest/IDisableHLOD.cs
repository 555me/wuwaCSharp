using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDisableHLOD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOperation.DisableHLOD;
			}
			return (EOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDisable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDisableHLOD GetRootAsIDisableHLOD(ByteBuffer _bb)
	{
		return GetRootAsIDisableHLOD(_bb, default);
	}

	public static IDisableHLOD GetRootAsIDisableHLOD(ByteBuffer _bb, IDisableHLOD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableHLOD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableHLOD> CreateIDisableHLOD(FlatBufferBuilder builder, EOperation Type = EOperation.DisableHLOD, bool IsDisable = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsDisable(builder, IsDisable);
		AddType(builder, Type);
		return EndIDisableHLOD(builder);
	}

	public static void StartIDisableHLOD(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsDisable(FlatBufferBuilder builder, bool isDisable)
	{
		builder.AddBool(1, isDisable, false);
	}

	public static Offset<IDisableHLOD> EndIDisableHLOD(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableHLOD>(builder.EndTable());
	}

	public IDisableHLODT UnPack()
	{
		IDisableHLODT disableHLODT = new IDisableHLODT();
		UnPackTo(disableHLODT);
		return disableHLODT;
	}

	public void UnPackTo(IDisableHLODT _o)
	{
		_o.Type = Type;
		_o.IsDisable = IsDisable;
	}

	public static Offset<IDisableHLOD> Pack(FlatBufferBuilder builder, IDisableHLODT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableHLOD(builder, _o.Type, _o.IsDisable);
	}
}
