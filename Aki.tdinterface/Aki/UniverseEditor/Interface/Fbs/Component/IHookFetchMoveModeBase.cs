using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookFetchMoveModeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHookFetchMoveMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHookFetchMoveMode.Uniform;
			}
			return (EHookFetchMoveMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHookFetchMoveModeBase GetRootAsIHookFetchMoveModeBase(ByteBuffer _bb)
	{
		return GetRootAsIHookFetchMoveModeBase(_bb, default);
	}

	public static IHookFetchMoveModeBase GetRootAsIHookFetchMoveModeBase(ByteBuffer _bb, IHookFetchMoveModeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookFetchMoveModeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHookFetchMoveModeBase> CreateIHookFetchMoveModeBase(FlatBufferBuilder builder, EHookFetchMoveMode Type = EHookFetchMoveMode.Uniform)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHookFetchMoveModeBase(builder);
	}

	public static void StartIHookFetchMoveModeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHookFetchMoveMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHookFetchMoveModeBase> EndIHookFetchMoveModeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookFetchMoveModeBase>(builder.EndTable());
	}

	public IHookFetchMoveModeBaseT UnPack()
	{
		IHookFetchMoveModeBaseT hookFetchMoveModeBaseT = new IHookFetchMoveModeBaseT();
		UnPackTo(hookFetchMoveModeBaseT);
		return hookFetchMoveModeBaseT;
	}

	public void UnPackTo(IHookFetchMoveModeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHookFetchMoveModeBase> Pack(FlatBufferBuilder builder, IHookFetchMoveModeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHookFetchMoveModeBase(builder, _o.Type);
	}
}
