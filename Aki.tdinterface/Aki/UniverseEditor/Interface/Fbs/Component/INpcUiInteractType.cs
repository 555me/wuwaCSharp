using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcUiInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return (ENpcUiInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcUiInteractType GetRootAsINpcUiInteractType(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractType(_bb, default);
	}

	public static INpcUiInteractType GetRootAsINpcUiInteractType(ByteBuffer _bb, INpcUiInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcUiInteractType> CreateINpcUiInteractType(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcUiInteractType(builder);
	}

	public static void StartINpcUiInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcUiInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcUiInteractType> EndINpcUiInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractType>(builder.EndTable());
	}

	public INpcUiInteractTypeT UnPack()
	{
		INpcUiInteractTypeT npcUiInteractTypeT = new INpcUiInteractTypeT();
		UnPackTo(npcUiInteractTypeT);
		return npcUiInteractTypeT;
	}

	public void UnPackTo(INpcUiInteractTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcUiInteractType> Pack(FlatBufferBuilder builder, INpcUiInteractTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcUiInteractType(builder, _o.Type);
	}
}
