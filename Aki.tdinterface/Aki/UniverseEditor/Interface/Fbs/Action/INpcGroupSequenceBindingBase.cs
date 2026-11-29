using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequenceBindingBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupSequenceBindingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupSequenceBindingType.StaticEntity;
			}
			return (ENpcGroupSequenceBindingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcGroupSequenceBindingBase GetRootAsINpcGroupSequenceBindingBase(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequenceBindingBase(_bb, default);
	}

	public static INpcGroupSequenceBindingBase GetRootAsINpcGroupSequenceBindingBase(ByteBuffer _bb, INpcGroupSequenceBindingBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequenceBindingBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcGroupSequenceBindingBase> CreateINpcGroupSequenceBindingBase(FlatBufferBuilder builder, ENpcGroupSequenceBindingType Type = ENpcGroupSequenceBindingType.StaticEntity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcGroupSequenceBindingBase(builder);
	}

	public static void StartINpcGroupSequenceBindingBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupSequenceBindingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcGroupSequenceBindingBase> EndINpcGroupSequenceBindingBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequenceBindingBase>(builder.EndTable());
	}

	public INpcGroupSequenceBindingBaseT UnPack()
	{
		INpcGroupSequenceBindingBaseT npcGroupSequenceBindingBaseT = new INpcGroupSequenceBindingBaseT();
		UnPackTo(npcGroupSequenceBindingBaseT);
		return npcGroupSequenceBindingBaseT;
	}

	public void UnPackTo(INpcGroupSequenceBindingBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcGroupSequenceBindingBase> Pack(FlatBufferBuilder builder, INpcGroupSequenceBindingBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcGroupSequenceBindingBase(builder, _o.Type);
	}
}
