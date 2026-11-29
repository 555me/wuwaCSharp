using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPromptStyleBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPromptStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPromptStyle.Default;
			}
			return (EPromptStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPromptStyleBase GetRootAsIPromptStyleBase(ByteBuffer _bb)
	{
		return GetRootAsIPromptStyleBase(_bb, default);
	}

	public static IPromptStyleBase GetRootAsIPromptStyleBase(ByteBuffer _bb, IPromptStyleBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPromptStyleBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPromptStyleBase> CreateIPromptStyleBase(FlatBufferBuilder builder, EPromptStyle Type = EPromptStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPromptStyleBase(builder);
	}

	public static void StartIPromptStyleBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPromptStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPromptStyleBase> EndIPromptStyleBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPromptStyleBase>(builder.EndTable());
	}

	public IPromptStyleBaseT UnPack()
	{
		IPromptStyleBaseT promptStyleBaseT = new IPromptStyleBaseT();
		UnPackTo(promptStyleBaseT);
		return promptStyleBaseT;
	}

	public void UnPackTo(IPromptStyleBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPromptStyleBase> Pack(FlatBufferBuilder builder, IPromptStyleBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPromptStyleBase(builder, _o.Type);
	}
}
