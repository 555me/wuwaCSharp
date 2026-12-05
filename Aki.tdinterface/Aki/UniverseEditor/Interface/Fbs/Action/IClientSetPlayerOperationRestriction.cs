using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientSetPlayerOperationRestriction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerOperationType.EnableAll;
			}
			return (EPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientSetPlayerOperationRestriction GetRootAsIClientSetPlayerOperationRestriction(ByteBuffer _bb)
	{
		return GetRootAsIClientSetPlayerOperationRestriction(_bb, default);
	}

	public static IClientSetPlayerOperationRestriction GetRootAsIClientSetPlayerOperationRestriction(ByteBuffer _bb, IClientSetPlayerOperationRestriction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientSetPlayerOperationRestriction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientSetPlayerOperationRestriction> CreateIClientSetPlayerOperationRestriction(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientSetPlayerOperationRestriction(builder);
	}

	public static void StartIClientSetPlayerOperationRestriction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientSetPlayerOperationRestriction> EndIClientSetPlayerOperationRestriction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientSetPlayerOperationRestriction>(builder.EndTable());
	}

	public IClientSetPlayerOperationRestrictionT UnPack()
	{
		IClientSetPlayerOperationRestrictionT clientSetPlayerOperationRestrictionT = new IClientSetPlayerOperationRestrictionT();
		UnPackTo(clientSetPlayerOperationRestrictionT);
		return clientSetPlayerOperationRestrictionT;
	}

	public void UnPackTo(IClientSetPlayerOperationRestrictionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientSetPlayerOperationRestriction> Pack(FlatBufferBuilder builder, IClientSetPlayerOperationRestrictionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientSetPlayerOperationRestriction(builder, _o.Type);
	}
}
