using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantResponseType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantResponseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantResponseType.PlayAnimation;
			}
			return (EGiantResponseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantResponseType GetRootAsIGiantResponseType(ByteBuffer _bb)
	{
		return GetRootAsIGiantResponseType(_bb, default);
	}

	public static IGiantResponseType GetRootAsIGiantResponseType(ByteBuffer _bb, IGiantResponseType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantResponseType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantResponseType> CreateIGiantResponseType(FlatBufferBuilder builder, EGiantResponseType Type = EGiantResponseType.PlayAnimation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGiantResponseType(builder);
	}

	public static void StartIGiantResponseType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantResponseType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGiantResponseType> EndIGiantResponseType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantResponseType>(builder.EndTable());
	}

	public IGiantResponseTypeT UnPack()
	{
		IGiantResponseTypeT giantResponseTypeT = new IGiantResponseTypeT();
		UnPackTo(giantResponseTypeT);
		return giantResponseTypeT;
	}

	public void UnPackTo(IGiantResponseTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGiantResponseType> Pack(FlatBufferBuilder builder, IGiantResponseTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantResponseType(builder, _o.Type);
	}
}
