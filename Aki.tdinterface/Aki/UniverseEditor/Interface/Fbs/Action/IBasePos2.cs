using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBasePos2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPos2 Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPos2.Player;
			}
			return (EPos2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBasePos2 GetRootAsIBasePos2(ByteBuffer _bb)
	{
		return GetRootAsIBasePos2(_bb, default);
	}

	public static IBasePos2 GetRootAsIBasePos2(ByteBuffer _bb, IBasePos2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBasePos2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBasePos2> CreateIBasePos2(FlatBufferBuilder builder, EPos2 Type = EPos2.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBasePos2(builder);
	}

	public static void StartIBasePos2(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPos2 type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBasePos2> EndIBasePos2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBasePos2>(builder.EndTable());
	}

	public IBasePos2T UnPack()
	{
		IBasePos2T basePos2T = new IBasePos2T();
		UnPackTo(basePos2T);
		return basePos2T;
	}

	public void UnPackTo(IBasePos2T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBasePos2> Pack(FlatBufferBuilder builder, IBasePos2T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBasePos2(builder, _o.Type);
	}
}
