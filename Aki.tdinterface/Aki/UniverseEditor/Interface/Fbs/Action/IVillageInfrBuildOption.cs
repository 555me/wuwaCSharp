using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVillageInfrBuildOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVillageInfrBuildType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVillageInfrBuildType.Village;
			}
			return (EVillageInfrBuildType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVillageInfrBuildOption GetRootAsIVillageInfrBuildOption(ByteBuffer _bb)
	{
		return GetRootAsIVillageInfrBuildOption(_bb, default);
	}

	public static IVillageInfrBuildOption GetRootAsIVillageInfrBuildOption(ByteBuffer _bb, IVillageInfrBuildOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVillageInfrBuildOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVillageInfrBuildOption> CreateIVillageInfrBuildOption(FlatBufferBuilder builder, EVillageInfrBuildType Type = EVillageInfrBuildType.Village)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVillageInfrBuildOption(builder);
	}

	public static void StartIVillageInfrBuildOption(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVillageInfrBuildType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVillageInfrBuildOption> EndIVillageInfrBuildOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVillageInfrBuildOption>(builder.EndTable());
	}

	public IVillageInfrBuildOptionT UnPack()
	{
		IVillageInfrBuildOptionT villageInfrBuildOptionT = new IVillageInfrBuildOptionT();
		UnPackTo(villageInfrBuildOptionT);
		return villageInfrBuildOptionT;
	}

	public void UnPackTo(IVillageInfrBuildOptionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVillageInfrBuildOption> Pack(FlatBufferBuilder builder, IVillageInfrBuildOptionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVillageInfrBuildOption(builder, _o.Type);
	}
}
