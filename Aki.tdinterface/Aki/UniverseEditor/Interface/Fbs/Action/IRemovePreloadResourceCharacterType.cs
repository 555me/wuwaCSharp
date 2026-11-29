using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadResourceCharacterType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERemovePreloadResourceObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return (ERemovePreloadResourceObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemovePreloadResourceCharacterType GetRootAsIRemovePreloadResourceCharacterType(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadResourceCharacterType(_bb, default);
	}

	public static IRemovePreloadResourceCharacterType GetRootAsIRemovePreloadResourceCharacterType(ByteBuffer _bb, IRemovePreloadResourceCharacterType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadResourceCharacterType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemovePreloadResourceCharacterType> CreateIRemovePreloadResourceCharacterType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRemovePreloadResourceCharacterType(builder);
	}

	public static void StartIRemovePreloadResourceCharacterType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRemovePreloadResourceCharacterType> EndIRemovePreloadResourceCharacterType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadResourceCharacterType>(builder.EndTable());
	}

	public IRemovePreloadResourceCharacterTypeT UnPack()
	{
		IRemovePreloadResourceCharacterTypeT removePreloadResourceCharacterTypeT = new IRemovePreloadResourceCharacterTypeT();
		UnPackTo(removePreloadResourceCharacterTypeT);
		return removePreloadResourceCharacterTypeT;
	}

	public void UnPackTo(IRemovePreloadResourceCharacterTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRemovePreloadResourceCharacterType> Pack(FlatBufferBuilder builder, IRemovePreloadResourceCharacterTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRemovePreloadResourceCharacterType(builder, _o.Type);
	}
}
