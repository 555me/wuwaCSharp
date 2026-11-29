using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IArcadeGameplayBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EArcadeGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EArcadeGameplayType.DropCatch;
			}
			return (EArcadeGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IArcadeGameplayBase GetRootAsIArcadeGameplayBase(ByteBuffer _bb)
	{
		return GetRootAsIArcadeGameplayBase(_bb, default);
	}

	public static IArcadeGameplayBase GetRootAsIArcadeGameplayBase(ByteBuffer _bb, IArcadeGameplayBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IArcadeGameplayBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IArcadeGameplayBase> CreateIArcadeGameplayBase(FlatBufferBuilder builder, EArcadeGameplayType Type = EArcadeGameplayType.DropCatch)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIArcadeGameplayBase(builder);
	}

	public static void StartIArcadeGameplayBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EArcadeGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IArcadeGameplayBase> EndIArcadeGameplayBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IArcadeGameplayBase>(builder.EndTable());
	}

	public IArcadeGameplayBaseT UnPack()
	{
		IArcadeGameplayBaseT arcadeGameplayBaseT = new IArcadeGameplayBaseT();
		UnPackTo(arcadeGameplayBaseT);
		return arcadeGameplayBaseT;
	}

	public void UnPackTo(IArcadeGameplayBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IArcadeGameplayBase> Pack(FlatBufferBuilder builder, IArcadeGameplayBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIArcadeGameplayBase(builder, _o.Type);
	}
}
