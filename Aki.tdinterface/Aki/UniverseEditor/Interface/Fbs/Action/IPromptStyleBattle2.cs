using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPromptStyleBattle2 : IFlatbufferObject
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

	public static IPromptStyleBattle2 GetRootAsIPromptStyleBattle2(ByteBuffer _bb)
	{
		return GetRootAsIPromptStyleBattle2(_bb, default);
	}

	public static IPromptStyleBattle2 GetRootAsIPromptStyleBattle2(ByteBuffer _bb, IPromptStyleBattle2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPromptStyleBattle2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPromptStyleBattle2> CreateIPromptStyleBattle2(FlatBufferBuilder builder, EPromptStyle Type = EPromptStyle.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPromptStyleBattle2(builder);
	}

	public static void StartIPromptStyleBattle2(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPromptStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPromptStyleBattle2> EndIPromptStyleBattle2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPromptStyleBattle2>(builder.EndTable());
	}

	public IPromptStyleBattle2T UnPack()
	{
		IPromptStyleBattle2T promptStyleBattle2T = new IPromptStyleBattle2T();
		UnPackTo(promptStyleBattle2T);
		return promptStyleBattle2T;
	}

	public void UnPackTo(IPromptStyleBattle2T _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPromptStyleBattle2> Pack(FlatBufferBuilder builder, IPromptStyleBattle2T _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPromptStyleBattle2(builder, _o.Type);
	}
}
