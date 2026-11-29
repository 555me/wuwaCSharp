using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProceduralMaterialType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralMaterialType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralMaterialType.CustomPrimitiveData;
			}
			return (EProceduralMaterialType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProceduralMaterialType GetRootAsIProceduralMaterialType(ByteBuffer _bb)
	{
		return GetRootAsIProceduralMaterialType(_bb, default);
	}

	public static IProceduralMaterialType GetRootAsIProceduralMaterialType(ByteBuffer _bb, IProceduralMaterialType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProceduralMaterialType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProceduralMaterialType> CreateIProceduralMaterialType(FlatBufferBuilder builder, EProceduralMaterialType Type = EProceduralMaterialType.CustomPrimitiveData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIProceduralMaterialType(builder);
	}

	public static void StartIProceduralMaterialType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EProceduralMaterialType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IProceduralMaterialType> EndIProceduralMaterialType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProceduralMaterialType>(builder.EndTable());
	}

	public IProceduralMaterialTypeT UnPack()
	{
		IProceduralMaterialTypeT proceduralMaterialTypeT = new IProceduralMaterialTypeT();
		UnPackTo(proceduralMaterialTypeT);
		return proceduralMaterialTypeT;
	}

	public void UnPackTo(IProceduralMaterialTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IProceduralMaterialType> Pack(FlatBufferBuilder builder, IProceduralMaterialTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProceduralMaterialType(builder, _o.Type);
	}
}
