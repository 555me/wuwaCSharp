using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerUI : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELimitPlayOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return (ELimitPlayOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILimitPlayerUI GetRootAsILimitPlayerUI(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerUI(_bb, default);
	}

	public static ILimitPlayerUI GetRootAsILimitPlayerUI(ByteBuffer _bb, ILimitPlayerUI obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerUI __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILimitPlayerUI> CreateILimitPlayerUI(FlatBufferBuilder builder, ELimitPlayOperation Type = ELimitPlayOperation.AllowCamera)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILimitPlayerUI(builder);
	}

	public static void StartILimitPlayerUI(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELimitPlayOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILimitPlayerUI> EndILimitPlayerUI(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerUI>(builder.EndTable());
	}

	public ILimitPlayerUIT UnPack()
	{
		ILimitPlayerUIT limitPlayerUIT = new ILimitPlayerUIT();
		UnPackTo(limitPlayerUIT);
		return limitPlayerUIT;
	}

	public void UnPackTo(ILimitPlayerUIT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILimitPlayerUI> Pack(FlatBufferBuilder builder, ILimitPlayerUIT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILimitPlayerUI(builder, _o.Type);
	}
}
