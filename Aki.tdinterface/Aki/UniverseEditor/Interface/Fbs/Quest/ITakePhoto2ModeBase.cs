using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2ModeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2Mode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2Mode.BeforeYourEyes;
			}
			return (ETakePhoto2Mode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2ModeBase GetRootAsITakePhoto2ModeBase(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2ModeBase(_bb, default);
	}

	public static ITakePhoto2ModeBase GetRootAsITakePhoto2ModeBase(ByteBuffer _bb, ITakePhoto2ModeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2ModeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2ModeBase> CreateITakePhoto2ModeBase(FlatBufferBuilder builder, ETakePhoto2Mode Type = ETakePhoto2Mode.BeforeYourEyes)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITakePhoto2ModeBase(builder);
	}

	public static void StartITakePhoto2ModeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETakePhoto2Mode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITakePhoto2ModeBase> EndITakePhoto2ModeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2ModeBase>(builder.EndTable());
	}

	public ITakePhoto2ModeBaseT UnPack()
	{
		ITakePhoto2ModeBaseT takePhoto2ModeBaseT = new ITakePhoto2ModeBaseT();
		UnPackTo(takePhoto2ModeBaseT);
		return takePhoto2ModeBaseT;
	}

	public void UnPackTo(ITakePhoto2ModeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITakePhoto2ModeBase> Pack(FlatBufferBuilder builder, ITakePhoto2ModeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2ModeBase(builder, _o.Type);
	}
}
