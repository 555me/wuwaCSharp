using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbNpcCurEnergy : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbNpcCurEnergy GetRootAsIBvbNpcCurEnergy(ByteBuffer _bb)
	{
		return GetRootAsIBvbNpcCurEnergy(_bb, default);
	}

	public static IBvbNpcCurEnergy GetRootAsIBvbNpcCurEnergy(ByteBuffer _bb, IBvbNpcCurEnergy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbNpcCurEnergy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbNpcCurEnergy> CreateIBvbNpcCurEnergy(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbNpcCurEnergy(builder);
	}

	public static void StartIBvbNpcCurEnergy(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbNpcCurEnergy> EndIBvbNpcCurEnergy(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbNpcCurEnergy>(builder.EndTable());
	}

	public IBvbNpcCurEnergyT UnPack()
	{
		IBvbNpcCurEnergyT bvbNpcCurEnergyT = new IBvbNpcCurEnergyT();
		UnPackTo(bvbNpcCurEnergyT);
		return bvbNpcCurEnergyT;
	}

	public void UnPackTo(IBvbNpcCurEnergyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbNpcCurEnergy> Pack(FlatBufferBuilder builder, IBvbNpcCurEnergyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbNpcCurEnergy(builder, _o.Type);
	}
}
