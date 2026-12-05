using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisPlayModeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETetrisPlayMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETetrisPlayMode.Normal;
			}
			return (ETetrisPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisPlayModeBase GetRootAsITetrisPlayModeBase(ByteBuffer _bb)
	{
		return GetRootAsITetrisPlayModeBase(_bb, default);
	}

	public static ITetrisPlayModeBase GetRootAsITetrisPlayModeBase(ByteBuffer _bb, ITetrisPlayModeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisPlayModeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITetrisPlayModeBase> CreateITetrisPlayModeBase(FlatBufferBuilder builder, ETetrisPlayMode Type = ETetrisPlayMode.Normal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITetrisPlayModeBase(builder);
	}

	public static void StartITetrisPlayModeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETetrisPlayMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITetrisPlayModeBase> EndITetrisPlayModeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisPlayModeBase>(builder.EndTable());
	}

	public ITetrisPlayModeBaseT UnPack()
	{
		ITetrisPlayModeBaseT tetrisPlayModeBaseT = new ITetrisPlayModeBaseT();
		UnPackTo(tetrisPlayModeBaseT);
		return tetrisPlayModeBaseT;
	}

	public void UnPackTo(ITetrisPlayModeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITetrisPlayModeBase> Pack(FlatBufferBuilder builder, ITetrisPlayModeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITetrisPlayModeBase(builder, _o.Type);
	}
}
