using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInfrActivityUpgradeInfrastructure : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInfrActivityUpgradeInfrastructure GetRootAsIInfrActivityUpgradeInfrastructure(ByteBuffer _bb)
	{
		return GetRootAsIInfrActivityUpgradeInfrastructure(_bb, default);
	}

	public static IInfrActivityUpgradeInfrastructure GetRootAsIInfrActivityUpgradeInfrastructure(ByteBuffer _bb, IInfrActivityUpgradeInfrastructure obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInfrActivityUpgradeInfrastructure __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInfrActivityUpgradeInfrastructure> CreateIInfrActivityUpgradeInfrastructure(FlatBufferBuilder builder, int Level = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddLevel(builder, Level);
		return EndIInfrActivityUpgradeInfrastructure(builder);
	}

	public static void StartIInfrActivityUpgradeInfrastructure(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(0, level, 0);
	}

	public static Offset<IInfrActivityUpgradeInfrastructure> EndIInfrActivityUpgradeInfrastructure(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInfrActivityUpgradeInfrastructure>(builder.EndTable());
	}

	public IInfrActivityUpgradeInfrastructureT UnPack()
	{
		IInfrActivityUpgradeInfrastructureT infrActivityUpgradeInfrastructureT = new IInfrActivityUpgradeInfrastructureT();
		UnPackTo(infrActivityUpgradeInfrastructureT);
		return infrActivityUpgradeInfrastructureT;
	}

	public void UnPackTo(IInfrActivityUpgradeInfrastructureT _o)
	{
		_o.Level = Level;
	}

	public static Offset<IInfrActivityUpgradeInfrastructure> Pack(FlatBufferBuilder builder, IInfrActivityUpgradeInfrastructureT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInfrActivityUpgradeInfrastructure(builder, _o.Level);
	}
}
