using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayInfoMappingBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayInfoMappingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayInfoMappingType.PunishReport;
			}
			return (ELevelPlayInfoMappingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayInfoMappingBase GetRootAsILevelPlayInfoMappingBase(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayInfoMappingBase(_bb, default);
	}

	public static ILevelPlayInfoMappingBase GetRootAsILevelPlayInfoMappingBase(ByteBuffer _bb, ILevelPlayInfoMappingBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayInfoMappingBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayInfoMappingBase> CreateILevelPlayInfoMappingBase(FlatBufferBuilder builder, ELevelPlayInfoMappingType Type = ELevelPlayInfoMappingType.PunishReport)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILevelPlayInfoMappingBase(builder);
	}

	public static void StartILevelPlayInfoMappingBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayInfoMappingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILevelPlayInfoMappingBase> EndILevelPlayInfoMappingBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayInfoMappingBase>(builder.EndTable());
	}

	public ILevelPlayInfoMappingBaseT UnPack()
	{
		ILevelPlayInfoMappingBaseT levelPlayInfoMappingBaseT = new ILevelPlayInfoMappingBaseT();
		UnPackTo(levelPlayInfoMappingBaseT);
		return levelPlayInfoMappingBaseT;
	}

	public void UnPackTo(ILevelPlayInfoMappingBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILevelPlayInfoMappingBase> Pack(FlatBufferBuilder builder, ILevelPlayInfoMappingBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelPlayInfoMappingBase(builder, _o.Type);
	}
}
