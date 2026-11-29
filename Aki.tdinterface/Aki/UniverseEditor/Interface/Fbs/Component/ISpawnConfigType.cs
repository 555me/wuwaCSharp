using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnConfigType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnConfigType.TemplateMatrix;
			}
			return (ESpawnConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnConfigType GetRootAsISpawnConfigType(ByteBuffer _bb)
	{
		return GetRootAsISpawnConfigType(_bb, default);
	}

	public static ISpawnConfigType GetRootAsISpawnConfigType(ByteBuffer _bb, ISpawnConfigType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnConfigType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawnConfigType> CreateISpawnConfigType(FlatBufferBuilder builder, ESpawnConfigType Type = ESpawnConfigType.TemplateMatrix)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISpawnConfigType(builder);
	}

	public static void StartISpawnConfigType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISpawnConfigType> EndISpawnConfigType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnConfigType>(builder.EndTable());
	}

	public ISpawnConfigTypeT UnPack()
	{
		ISpawnConfigTypeT spawnConfigTypeT = new ISpawnConfigTypeT();
		UnPackTo(spawnConfigTypeT);
		return spawnConfigTypeT;
	}

	public void UnPackTo(ISpawnConfigTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISpawnConfigType> Pack(FlatBufferBuilder builder, ISpawnConfigTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISpawnConfigType(builder, _o.Type);
	}
}
