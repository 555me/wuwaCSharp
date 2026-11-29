using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPrompt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GeneralTextId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPrompt GetRootAsIPrompt(ByteBuffer _bb)
	{
		return GetRootAsIPrompt(_bb, default);
	}

	public static IPrompt GetRootAsIPrompt(ByteBuffer _bb, IPrompt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrompt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPrompt> CreateIPrompt(FlatBufferBuilder builder, int GeneralTextId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddGeneralTextId(builder, GeneralTextId);
		return EndIPrompt(builder);
	}

	public static void StartIPrompt(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddGeneralTextId(FlatBufferBuilder builder, int generalTextId)
	{
		builder.AddInt(0, generalTextId, 0);
	}

	public static Offset<IPrompt> EndIPrompt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPrompt>(builder.EndTable());
	}

	public IPromptT UnPack()
	{
		IPromptT promptT = new IPromptT();
		UnPackTo(promptT);
		return promptT;
	}

	public void UnPackTo(IPromptT _o)
	{
		_o.GeneralTextId = GeneralTextId;
	}

	public static Offset<IPrompt> Pack(FlatBufferBuilder builder, IPromptT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPrompt(builder, _o.GeneralTextId);
	}
}
