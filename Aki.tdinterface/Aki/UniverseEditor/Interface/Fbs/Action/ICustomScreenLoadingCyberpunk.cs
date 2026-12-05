using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomScreenLoadingCyberpunk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECustomScreenLoading Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECustomScreenLoading.Cyberpunk;
			}
			return (ECustomScreenLoading)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomScreenLoadingCyberpunk GetRootAsICustomScreenLoadingCyberpunk(ByteBuffer _bb)
	{
		return GetRootAsICustomScreenLoadingCyberpunk(_bb, default);
	}

	public static ICustomScreenLoadingCyberpunk GetRootAsICustomScreenLoadingCyberpunk(ByteBuffer _bb, ICustomScreenLoadingCyberpunk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomScreenLoadingCyberpunk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICustomScreenLoadingCyberpunk> CreateICustomScreenLoadingCyberpunk(FlatBufferBuilder builder, ECustomScreenLoading Type = ECustomScreenLoading.Cyberpunk)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICustomScreenLoadingCyberpunk(builder);
	}

	public static void StartICustomScreenLoadingCyberpunk(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECustomScreenLoading type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICustomScreenLoadingCyberpunk> EndICustomScreenLoadingCyberpunk(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomScreenLoadingCyberpunk>(builder.EndTable());
	}

	public ICustomScreenLoadingCyberpunkT UnPack()
	{
		ICustomScreenLoadingCyberpunkT customScreenLoadingCyberpunkT = new ICustomScreenLoadingCyberpunkT();
		UnPackTo(customScreenLoadingCyberpunkT);
		return customScreenLoadingCyberpunkT;
	}

	public void UnPackTo(ICustomScreenLoadingCyberpunkT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICustomScreenLoadingCyberpunk> Pack(FlatBufferBuilder builder, ICustomScreenLoadingCyberpunkT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICustomScreenLoadingCyberpunk(builder, _o.Type);
	}
}
