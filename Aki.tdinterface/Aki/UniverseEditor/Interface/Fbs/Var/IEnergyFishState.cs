using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnergyFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnergyFishState.Spline;
			}
			return (EEnergyFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnergyFishState GetRootAsIEnergyFishState(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishState(_bb, default);
	}

	public static IEnergyFishState GetRootAsIEnergyFishState(ByteBuffer _bb, IEnergyFishState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnergyFishState> CreateIEnergyFishState(FlatBufferBuilder builder, EEnergyFishState Type = EEnergyFishState.Spline)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnergyFishState(builder);
	}

	public static void StartIEnergyFishState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnergyFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnergyFishState> EndIEnergyFishState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnergyFishState>(builder.EndTable());
	}

	public IEnergyFishStateT UnPack()
	{
		IEnergyFishStateT energyFishStateT = new IEnergyFishStateT();
		UnPackTo(energyFishStateT);
		return energyFishStateT;
	}

	public void UnPackTo(IEnergyFishStateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnergyFishState> Pack(FlatBufferBuilder builder, IEnergyFishStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnergyFishState(builder, _o.Type);
	}
}
