using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDefaultLookAtType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDefaultLookAtType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDefaultLookAtType.LookAtBubbleEntity;
			}
			return (EDefaultLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDefaultLookAtType GetRootAsIDefaultLookAtType(ByteBuffer _bb)
	{
		return GetRootAsIDefaultLookAtType(_bb, default);
	}

	public static IDefaultLookAtType GetRootAsIDefaultLookAtType(ByteBuffer _bb, IDefaultLookAtType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDefaultLookAtType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDefaultLookAtType> CreateIDefaultLookAtType(FlatBufferBuilder builder, EDefaultLookAtType Type = EDefaultLookAtType.LookAtBubbleEntity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDefaultLookAtType(builder);
	}

	public static void StartIDefaultLookAtType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDefaultLookAtType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDefaultLookAtType> EndIDefaultLookAtType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDefaultLookAtType>(builder.EndTable());
	}

	public IDefaultLookAtTypeT UnPack()
	{
		IDefaultLookAtTypeT defaultLookAtTypeT = new IDefaultLookAtTypeT();
		UnPackTo(defaultLookAtTypeT);
		return defaultLookAtTypeT;
	}

	public void UnPackTo(IDefaultLookAtTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDefaultLookAtType> Pack(FlatBufferBuilder builder, IDefaultLookAtTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDefaultLookAtType(builder, _o.Type);
	}
}
